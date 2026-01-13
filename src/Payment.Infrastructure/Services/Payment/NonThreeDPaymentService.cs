using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.ValueObjects;
using ContractV1 = Payment.Contract.V1.Payments;
using DomainModel = Payment.Domain.Models;

namespace Payment.Infrastructure.Services.Processing;

public class NonThreeDPaymentService : INonThreeDPaymentService
{
    private readonly IMerchantContextService _merchantContextService;
    private readonly ICardService _cardService;
    private readonly IConnectorSelectionService _connectorSelectionService;
    private readonly ITransactionBuilderService _transactionBuilderService;
    private readonly IBuyerManagementService _buyerManagementService;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IConnectorRouter _connectorRouter;
    private readonly ILogger<NonThreeDPaymentService> _logger;

    public NonThreeDPaymentService(
        IMerchantContextService merchantContextService,
        ICardService cardService,
        IConnectorSelectionService connectorSelectionService,
        ITransactionBuilderService transactionBuilderService,
        IBuyerManagementService buyerManagementService,
        IRepository<Transaction> transactionRepository,
        IAppDbContext dbContext,
        IConnectorRouter connectorRouter,
        ILogger<NonThreeDPaymentService> logger)
    {
        _merchantContextService = merchantContextService;
        _cardService = cardService;
        _connectorSelectionService = connectorSelectionService;
        _transactionBuilderService = transactionBuilderService;
        _buyerManagementService = buyerManagementService;
        _transactionRepository = transactionRepository;
        _dbContext = dbContext;
        _connectorRouter = connectorRouter;
        _logger = logger;
    }

    public async Task<Result<ContractV1.PaymentResponse>> ProcessPaymentAsync(ContractV1.PaymentContractRequest request, CancellationToken ct = default)
    {
        try
        {
            // 1. Validate & Get Merchant (Centralized)
            var merchantResult = await _merchantContextService.GetAndValidateMerchantAsync(request.MerchantId, ct);
            if (!merchantResult.IsSuccess || merchantResult.Value == null)
            {
                return Result<ContractV1.PaymentResponse>.Failure(
                    merchantResult.ErrorCode,
                    merchantResult.Error,
                    merchantResult.ErrorCategory);
            }
            var merchant = merchantResult.Value;

            // 2. Get or Create Card (Centralized Logic)
            var pan = request.Card?.Number ?? "";
            short.TryParse(request.Card?.ExpireMonth, out var expMonth);
            short.TryParse(request.Card?.ExpireYear, out var expYear);

            var cardEntity = await _cardService.CreateCardInstanceAsync(
                pan,
                request.Card?.HolderName ?? "",
                expMonth,
                expYear,
                request.Buyer?.Id != null && Guid.TryParse(request.Buyer.Id, out var buyerId) ? buyerId : null,
                ct
            );

            await _cardService.SaveCardAsync(cardEntity, ct);
            var maskedPan = _cardService.MaskPan(pan, cardEntity.Last4);

            // 3. Select Connector (Centralized)
            var binNumber = pan.Length >= 6 ? pan[..6] : "";
            var connectorResult = await _connectorSelectionService.SelectConnectorConfigAsync(
                binNumber,
                request.Amount.Amount,
                request.Amount.Currency,
                merchant.Id.ToString(),
                ct);

            if (!connectorResult.IsSuccess || connectorResult.Value == null)
            {
                return Result<ContractV1.PaymentResponse>.Failure(
                    connectorResult.ErrorCode,
                    connectorResult.Error,
                    connectorResult.ErrorCategory);
            }
            var connectorConfig = connectorResult.Value;

            // 4. Build Transaction (Centralized)
            var transaction = _transactionBuilderService.BuildTransaction(
                merchant.Id,
                connectorConfig.Id,
                request,
                cardEntity,
                maskedPan,
                connectorConfig.Connector?.Bank?.Code,
                is3DSecure: false
            );

            // 5. Create Buyer with Addresses (Centralized)
            var buyer = await _buyerManagementService.CreateBuyerWithAddressesAsync(
                request.Buyer,
                request.BillingAddress,
                request.ShippingAddress,
                transaction.Id,
                ct);

            if (buyer != null)
            {
                transaction.SetBuyer(buyer);
            }

            // 6. Add Basket Items (Centralized)
            await _transactionBuilderService.AddBasketItemsAsync(transaction, request.BasketItems, ct);

            _logger.LogInformation("Saving new Transaction: Id={Id}, MerchantId={MerchantId}, Amount={Amount}, Currency={Currency}, Installment={Installment}",
                transaction.Id, transaction.MerchantId, transaction.Amount, transaction.Currency, transaction.InstallmentCount);

            await _transactionRepository.AddAsync(transaction, ct);
            await _dbContext.SaveChangesAsync(ct);

            // 5. Prepare Router Data
            var domainRequest = MapToDomainRequest(request, transaction.Id.ToString());

            var routerData = PaymentRouterData<DomainModel.PaymentRequest, DomainModel.PaymentResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: merchant.Id.ToString(),
                config: connectorConfig,
                request: domainRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 6. Get Connector
            var connector = _connectorRouter.GetConnector(connectorConfig);

            // 7. Execute Payment
            transaction.MarkAsProcessing();
            // No need to call Update() - entity is already tracked by EF Core
            await _dbContext.SaveChangesAsync(ct);

            var resultData = await connector.ProcessPaymentAsync(routerData, ct);

            // 8. Update Transaction based on result
            if (resultData.Response != null && resultData.Response.IsSuccess)
            {
                transaction.MarkAsCompleted();
                _logger.LogDebug("Transaction completed: {TransactionId}", transaction.Id);
            }
            else
            {
                transaction.MarkAsFailed(
                    resultData.Response?.Error?.Code ?? "UNKNOWN_ERROR",
                    resultData.Response?.Error?.Message ?? "Payment failed"
                );
            }

            // Create and populate TransactionDetails
            await SaveTransactionDetailsAsync(transaction, request, resultData.Response, ct);

            // No need to call Update() - entity is already tracked by EF Core
            await _dbContext.SaveChangesAsync(ct);

            // 9. Return Response
            return BuildResponse(transaction, request, cardEntity, connectorConfig, maskedPan, resultData.Response);
        }
        catch (DbUpdateException dbEx)
        {
            var baseException = dbEx.GetBaseException();
            _logger.LogError(dbEx, "Database update error in ProcessPaymentAsync. Base Exception: {Message}", baseException.Message);
            return Result<ContractV1.PaymentResponse>.Failure(
                ErrorCodes.SystemError, 
                $"Database Error: {baseException.Message}", 
                ErrorCategories.SystemError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment. Full Exception: {Exception}", ex.ToString());
            return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.SystemError, ex.Message + (ex.InnerException != null ? " Inner: " + ex.InnerException.Message : ""), ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.PaymentResponse>> GetPaymentStatusAsync(Guid transactionId, CancellationToken ct = default)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
        if (transaction == null)
        {
            return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.TransactionNotFound, "Transaction not found", ErrorCategories.NotFound);
        }

        var response = new ContractV1.PaymentResponse
        {
            IsSuccess = transaction.Status == TransactionStatus.Completed,
            TransactionId = transaction.Id.ToString(),
        };
        
        if (transaction.Status == TransactionStatus.Failed)
        {
             response.Error = new ContractV1.PaymentError
             {
                 Code = transaction.Details?.ErrorCode ?? "UNKNOWN",
                 Message = transaction.Details?.ErrorMessage ?? "Failed"
             };
        }

        return Result<ContractV1.PaymentResponse>.Success(response);
    }

    private DomainModel.PaymentRequest MapToDomainRequest(ContractV1.PaymentContractRequest request, string transactionId)
    {
        return new DomainModel.PaymentRequest
        {
            TransactionId = transactionId,
            MerchantId = request.MerchantId,
            Amount = request.Amount,
            Installment = request.Installment,
            Card = request.Card != null ? new DomainModel.CardInfo
            {
                HolderName = request.Card.HolderName,
                Number = request.Card.Number,
                ExpireMonth = request.Card.ExpireMonth,
                ExpireYear = request.Card.ExpireYear,
                Cvv = request.Card.Cvv
            } : new DomainModel.CardInfo(),
            Buyer = request.Buyer != null ? new DomainModel.BuyerInfo
            {
                Id = request.Buyer.Id ?? string.Empty,
                Name = request.Buyer.Name ?? string.Empty,
                Surname = request.Buyer.Surname ?? string.Empty,
                IdentityNumber = request.Buyer.IdentityNumber ?? string.Empty,
                Email = request.Buyer.Email ?? string.Empty,
                Phone = request.Buyer.Phone ?? string.Empty,
                IpAddress = request.Buyer.IpAddress ?? string.Empty
            } : null,
            BillingAddress = request.BillingAddress != null ? new DomainModel.AddressInfo
            {
                ContactName = request.BillingAddress.ContactName,
                City = request.BillingAddress.City,
                Country = request.BillingAddress.Country,
                Address = request.BillingAddress.Address,
                PostalCode = request.BillingAddress.PostalCode
            } : null,
            ShippingAddress = request.ShippingAddress != null ? new DomainModel.AddressInfo
            {
                ContactName = request.ShippingAddress.ContactName,
                City = request.ShippingAddress.City,
                Country = request.ShippingAddress.Country,
                Address = request.ShippingAddress.Address,
                PostalCode = request.ShippingAddress.PostalCode
            } : null,
            ExternalId = request.ExternalId,
            BasketId = request.BasketId,
            Description = request.Description,
            BasketItems = request.BasketItems?.Select(i => new DomainModel.BasketItemInfo
            {
                Id = i.Id,
                Name = i.Name,
                Quantity = i.Quantity,
                Price = new Domain.ValueObjects.Money(i.Price, request.Amount.Currency)
            }).ToList(),
            Metadata = request.Metadata
        };
    }

    private async Task SaveTransactionDetailsAsync(
        Transaction transaction, 
        ContractV1.PaymentContractRequest request, 
        DomainModel.PaymentResponse? response,
        CancellationToken ct)
    {
        var transactionDetails = TransactionDetails.Create(transaction.Id);
        
        if (response != null)
        {
            transactionDetails.SetProviderReferences(
                response.ConnectorPaymentId,
                response.AuthCode,
                response.HostReference
            );
            
            if (!string.IsNullOrEmpty(response.RawResponse))
            {
                string safeRawResponse;
                try 
                {
                    using var doc = JsonDocument.Parse(response.RawResponse);
                    safeRawResponse = response.RawResponse;
                }
                catch
                {
                    safeRawResponse = JsonSerializer.Serialize(new { Raw = response.RawResponse });
                }
                transactionDetails.SetProviderRawResponse(safeRawResponse);
            }
            
            if (!response.IsSuccess && response.Error != null)
            {
                transactionDetails.SetError(
                    response.Error.Code ?? "UNKNOWN",
                    response.Error.Message ?? "Unknown error"
                );
            }
        }
        
        if (!string.IsNullOrEmpty(request.Buyer?.IpAddress))
        {
            transactionDetails.SetIpAddress(request.Buyer.IpAddress);
        }
        
        _dbContext.TransactionDetails.Add(transactionDetails);
        _logger.LogInformation("Saving TransactionDetails: TransactionId={TransactionId}, IP={Ip}, ProviderTxId={ProviderTxId}", 
            transaction.Id, transactionDetails.IpAddress, transactionDetails.ProviderTransactionId);
            
        await _dbContext.SaveChangesAsync(ct);
    }

    private Result<ContractV1.PaymentResponse> BuildResponse(
        Transaction transaction,
        ContractV1.PaymentContractRequest request,
        Card cardEntity,
        ConnectorConfiguration connectorConfig,
        string maskedPan,
        DomainModel.PaymentResponse? response)
    {
        if (response != null)
        {
            var contractResponse = new ContractV1.PaymentResponse
            {
                IsSuccess = response.IsSuccess,
                TransactionId = transaction.Id.ToString(),
                ExternalId = request.ExternalId,
                PaymentId = transaction.BasketId,
                ConnectorPaymentId = response.ConnectorPaymentId,
                AuthCode = response.AuthCode,
                HostReference = response.HostReference,
                Connector = connectorConfig.Connector?.Name,
                Amount = new Domain.ValueObjects.Money(transaction.Amount, transaction.Currency),
                Installment = transaction.InstallmentCount,
                Card = new ContractV1.CardResponseInfo
                {
                    MaskedNumber = maskedPan,
                    BinNumber = cardEntity.BinNumber.ToString(),
                    LastFourDigits = cardEntity.Last4,
                    Type = cardEntity.CardType?.ToString() ?? "UNKNOWN",
                    Association = cardEntity.CardAssociation?.ToString(),
                    Brand = cardEntity.CardBrand?.ToString()
                },
                Timestamp = DateTime.UtcNow
            };
            
            if (!response.IsSuccess)
            {
                contractResponse.Error = new ContractV1.PaymentError
                {
                    Code = response.Error?.Code ?? "UNKNOWN",
                    Message = response.Error?.Message ?? "Unknown error",
                    ErrorGroup = MapErrorCategory(response.Error?.Code),
                    ConnectorCode = response.Error?.ConnectorCode,
                    ConnectorMessage = response.Error?.ConnectorMessage
                };
            }
            
            return Result<ContractV1.PaymentResponse>.Success(contractResponse);
        }
        else
        {
            return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.PaymentFailed, "No response from connector", ErrorCategories.ConnectorError);
        }
    }

    private static string? MapErrorCategory(string? errorCode)
    {
        if (string.IsNullOrEmpty(errorCode)) return null;
        
        return errorCode switch
        {
            "CARD_EXPIRED" or "INVALID_CARD" or "LOST_CARD" or "STOLEN_CARD" 
                or "INSUFFICIENT_FUNDS" or "PAYMENT_DECLINED" => "CARD_ERROR",
            "INVALID_REQUEST" or "VALIDATION_ERROR" or "INVALID_AMOUNT" 
                or "INVALID_CURRENCY" => "VALIDATION_ERROR",
            "FRAUD_DETECTED" or "HIGH_RISK" or "BLOCKED_CARD" => "FRAUD_ERROR",
            "CONNECTOR_ERROR" or "BANK_ERROR" or "TIMEOUT" => "CONNECTOR_ERROR",
            "SYSTEM_ERROR" or "CONFIGURATION_ERROR" => "SYSTEM_ERROR",
            _ => "UNKNOWN"
        };
    }
}

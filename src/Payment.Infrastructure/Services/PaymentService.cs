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
using AddressVO = Payment.Domain.ValueObjects.AddressInfo;

using ContractV1 = Payment.Contract.V1.Payments;
using DomainModel = Payment.Domain.Models;

namespace Payment.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRouter _paymentRouter;
    private readonly IConnectorRouter _connectorRouter;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<Merchant> _merchantRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IAppDbContext _dbContext;
    private readonly ISplitCalculator _splitCalculator;
    private readonly ILogger<PaymentService> _logger;
    private readonly ICardService _cardService;
    private readonly IMerchantContextService _merchantContextService;
    private readonly IConnectorSelectionService _connectorSelectionService;
    private readonly IBuyerManagementService _buyerManagementService;
    private readonly ITransactionBuilderService _transactionBuilderService;
    private readonly IThreeDSecureService _threeDSecureService;

    public PaymentService(
        IPaymentRouter paymentRouter,
        IConnectorRouter connectorRouter,
        IRepository<Transaction> transactionRepository,
        IRepository<Merchant> merchantRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IAppDbContext dbContext,
        ISplitCalculator splitCalculator,
        ILogger<PaymentService> logger,
        ICardService cardService,
        IMerchantContextService merchantContextService,
        IConnectorSelectionService connectorSelectionService,
        IBuyerManagementService buyerManagementService,
        ITransactionBuilderService transactionBuilderService,
        IThreeDSecureService threeDSecureService)
    {
        _paymentRouter = paymentRouter;
        _connectorRouter = connectorRouter;
        _transactionRepository = transactionRepository;
        _merchantRepository = merchantRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _dbContext = dbContext;
        _splitCalculator = splitCalculator;
        _logger = logger;
        _cardService = cardService;
        _merchantContextService = merchantContextService;
        _connectorSelectionService = connectorSelectionService;
        _buyerManagementService = buyerManagementService;
        _transactionBuilderService = transactionBuilderService;
        _threeDSecureService = threeDSecureService;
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

            // Use centralized masking
            var maskedPan = _cardService.MaskPan(pan, cardEntity.Last4);

            // 3. Select Connector (Centralized - solves N+1 query)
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
            // Map Contract Request to Domain Request
            var domainRequest = new DomainModel.PaymentRequest
            {
                TransactionId = transaction.Id.ToString(),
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
            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            var resultData = await connector.ProcessPaymentAsync(routerData, ct);

            // 8. Update Transaction based on result
            if (resultData.Response != null && resultData.Response.IsSuccess)
            {
                transaction.MarkAsCompleted();

                // SplitRules feature removed - skip split calculation
                _logger.LogDebug("Split calculation skipped (feature removed) for Transaction {TransactionId}", transaction.Id);
            }
            else
            {
                transaction.MarkAsFailed(
                    resultData.Response?.Error?.Code ?? "UNKNOWN_ERROR",
                    resultData.Response?.Error?.Message ?? "Payment failed"
                );
            }

            // Create and populate TransactionDetails with provider references
            var transactionDetails = TransactionDetails.Create(transaction.Id);
            if (resultData.Response != null)
            {
                transactionDetails.SetProviderReferences(
                    resultData.Response.ConnectorPaymentId,
                    resultData.Response.AuthCode,
                    resultData.Response.HostReference
                );
                
                // Store raw provider response for debugging/compliance
                if (!string.IsNullOrEmpty(resultData.Response.RawResponse))
                {
                    // Ensure it's valid JSON, otherwise wrap it
                    string safeRawResponse;
                    try 
                    {
                        using var doc = JsonDocument.Parse(resultData.Response.RawResponse);
                        safeRawResponse = resultData.Response.RawResponse;
                    }
                    catch
                    {
                        safeRawResponse = JsonSerializer.Serialize(new { Raw = resultData.Response.RawResponse });
                    }
                    transactionDetails.SetProviderRawResponse(safeRawResponse);
                }
                
                // Store error info if failed
                if (!resultData.Response.IsSuccess && resultData.Response.Error != null)
                {
                    transactionDetails.SetError(
                        resultData.Response.Error.Code ?? "UNKNOWN",
                        resultData.Response.Error.Message ?? "Unknown error"
                    );
                }
            }
            
            // Set buyer IP if available
            if (!string.IsNullOrEmpty(request.Buyer?.IpAddress))
            {
                transactionDetails.SetIpAddress(request.Buyer.IpAddress);
            }
            
            _dbContext.TransactionDetails.Add(transactionDetails);
            
            _transactionRepository.Update(transaction);

            _logger.LogInformation("Saving TransactionDetails: TransactionId={TransactionId}, IP={Ip}, ProviderTxId={ProviderTxId}", 
                transaction.Id, transactionDetails.IpAddress, transactionDetails.ProviderTransactionId);

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException dbEx)
            {
                var baseEx = dbEx.GetBaseException();
                _logger.LogError(dbEx, "Database update failed for TransactionDetails. TransactionId: {TransactionId}. Error: {Error}. Entries: {Entries}", 
                    transaction.Id,
                    baseEx.Message,
                    string.Join(", ", dbEx.Entries.Select(e => e.ToString())));
                throw;
            }

            // 9. Return Response - populate all fields for enterprise API quality
            if (resultData.Response != null)
            {
                var contractResponse = new ContractV1.PaymentResponse
                {
                    IsSuccess = resultData.Response.IsSuccess,
                    TransactionId = transaction.Id.ToString(),
                    ExternalId = request.ExternalId,
                    PaymentId = transaction.BasketId,
                    ConnectorPaymentId = resultData.Response.ConnectorPaymentId,
                    AuthCode = resultData.Response.AuthCode,
                    HostReference = resultData.Response.HostReference,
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
                
                if (!resultData.Response.IsSuccess)
                {
                    contractResponse.Error = new ContractV1.PaymentError
                    {
                        Code = resultData.Response.Error?.Code ?? "UNKNOWN",
                        Message = resultData.Response.Error?.Message ?? "Unknown error",
                        ErrorGroup = MapErrorCategory(resultData.Response.Error?.Code),
                        ConnectorCode = resultData.Response.Error?.ConnectorCode,
                        ConnectorMessage = resultData.Response.Error?.ConnectorMessage
                    };
                }
                
                return Result<ContractV1.PaymentResponse>.Success(contractResponse);
            }
            else
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.PaymentFailed, "No response from connector", ErrorCategories.ConnectorError);
            }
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

    public async Task<Result<ContractV1.InitThreeDSecureResponse>> InitThreeDSecureAsync(
        Guid transactionId, 
        ContractV1.InitThreeDSecureRequest request, 
        CancellationToken ct = default)
    {
        try
        {
            var domainRequest = new DomainModel.InitThreeDSecureRequest
            {
                TransactionId = transactionId.ToString(),
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl,
                Card = request.Card != null ? new DomainModel.CardInfo 
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                } : null
            };

            var result = await _threeDSecureService.InitializeAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Success(new ContractV1.InitThreeDSecureResponse
                {
                    Success = result.Data.Success,
                    ThreeDSessionId = result.Data.ThreeDSessionId,
                    Method = result.Data.Method.ToString(),
                    RedirectUrl = result.Data.RedirectUrl,
                    HtmlContent = result.Data.HtmlContent,
                    ExpiresAt = result.Data.ExpiresAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Secure init failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3DS for transaction {TransactionId}", transactionId);
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                ErrorCodes.SystemError, 
                ex.Message,
                ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.InitThreeDSecureResponse>> Init3DPaymentAsync(
        ContractV1.Init3DPaymentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var domainRequest = new DomainModel.Init3DPaymentRequest
            {
                MerchantId = request.MerchantId,
                Amount = new Domain.ValueObjects.Money(request.Amount.Amount, request.Amount.Currency),
                Installment = request.Installment,
                Card = request.Card != null ? new DomainModel.CardInfo 
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                } : null,
                Buyer = request.Buyer != null ? new DomainModel.BuyerInfo 
                {
                    Id = request.Buyer.Id,
                    Name = request.Buyer.Name,
                    Surname = request.Buyer.Surname,
                    IdentityNumber = request.Buyer.IdentityNumber,
                    Email = request.Buyer.Email,
                    Phone = request.Buyer.Phone,
                    IpAddress = request.Buyer.IpAddress
                } : null,
                BasketItems = request.BasketItems?.Select(item => new DomainModel.BasketItemInfo
                {
                    Id = item.Id,
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Price = new Domain.ValueObjects.Money(item.Price, request.Amount.Currency)
                }).ToList(),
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
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl
            };

            var result = await _threeDSecureService.Init3DPaymentAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Success(new ContractV1.InitThreeDSecureResponse
                {
                    Success = result.Data.Success,
                    ThreeDSessionId = result.Data.ThreeDSessionId,
                    Method = result.Data.Method.ToString(),
                    RedirectUrl = result.Data.RedirectUrl,
                    HtmlContent = result.Data.HtmlContent,
                    ExpiresAt = result.Data.ExpiresAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Payment init failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3D payment for merchant {MerchantId}", request.MerchantId);
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                ErrorCodes.SystemError, 
                ex.Message,
                ErrorCategories.SystemError);
        }
    }
    public async Task<Result<ContractV1.ThreeDSecureCallbackResult>> ProcessThreeDSecureCallbackAsync(
        string sessionId,
        string? mdStatus,
        string? cavv,
        string? eci,
        string? xid,
        string? hash,
        CancellationToken ct = default)
    {
        try
        {
            var domainRequest = new DomainModel.Complete3DSecureRequest
            {
                SessionId = sessionId,
                MdStatus = mdStatus,
                Cavv = cavv,
                Eci = eci,
                Xid = xid,
                Hash = hash
            };

            var result = await _threeDSecureService.ProcessCallbackAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.ThreeDSecureCallbackResult>.Success(new ContractV1.ThreeDSecureCallbackResult
                {
                    Success = result.Data.Success,
                    TransactionId = result.Data.TransactionId,
                    ErrorCode = result.Data.ErrorCode,
                    ErrorMessage = result.Data.ErrorMessage,
                    RedirectUrl = "/payment/result"
                });
            }

            return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Callback processing failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing 3DS callback for session {SessionId}", sessionId);
            return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(
                ErrorCodes.SystemError, 
                ex.Message,
                ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.Complete3DSecureResponse>> Complete3DSecureAsync(
        Guid transactionId,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _threeDSecureService.CompleteAsync(new DomainModel.Complete3DSecureRequest { TransactionId = transactionId.ToString() }, ct);
            
            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.Complete3DSecureResponse>.Success(new ContractV1.Complete3DSecureResponse
                {
                    TransactionId = Guid.Parse(result.Data.TransactionId),
                    Status = result.Data.Status,
                    Message = result.Data.Message,
                    ProvisionCode = result.Data.ProvisionCode,
                    CompletedAt = result.Data.CompletedAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.Complete3DSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Complete failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
             _logger.LogError(ex, "Error completing 3DS for transaction {TransactionId}", transactionId);
             return Result<ContractV1.Complete3DSecureResponse>.Failure(
                 ErrorCodes.SystemError,
                 ex.Message,
                 ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.VoidTransactionResponse>> VoidTransactionAsync(
        Guid transactionId,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Void operation initiated: TransactionId={TransactionId}, Reason={Reason}",
                transactionId,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Void failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Domain Validation (will be done in MarkAsCanceled)
            try
            {
                transaction.MarkAsCanceled(reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Void validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 3. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 4. Get Void Connector
            var voidConnector = _connectorRouter.GetVoidConnector(connectorConfig);
            if (voidConnector == null)
            {
                _logger.LogWarning(
                    "Void connector not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Void operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 5. Prepare Router Data
            var voidRequest = new DomainModel.VoidRequest
            {
                TransactionId = transactionId.ToString()
            };

            var routerData = PaymentRouterData<DomainModel.VoidRequest, DomainModel.VoidResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: voidRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 6. Call Bank API
            _logger.LogInformation(
                "Calling void connector: TransactionId={TransactionId}, Connector={Connector}",
                transactionId,
                connectorConfig.Connector?.Type);

            var voidResult = await voidConnector.ProcessVoidAsync(routerData, ct);

            // 7. Update Transaction based on Bank Response
            if (voidResult.Response == null || !voidResult.Response.IsSuccess)
            {
                var errorMessage = voidResult.Response?.ErrorMessage ?? "Bank void operation failed";

                _logger.LogError(
                    "Bank void failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                // Revert void status (transaction stays in original status)
                // Note: We can't easily revert the domain changes, so we'll just not persist them
                // TODO: Consider using saga pattern or transaction rollback

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.PaymentFailed,
                    $"Void operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 8. Persist (Domain Event will be dispatched)
            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Void operation completed successfully: TransactionId={TransactionId}",
                transactionId);

            // 9. Return Response
            return Result<ContractV1.VoidTransactionResponse>.Success(new ContractV1.VoidTransactionResponse
            {
                TransactionId = transaction.Id.ToString(),
                Status = "VOIDED",
                VoidedAt = transaction.UpdatedAt,
                Message = "Transaction voided successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error voiding transaction {TransactionId}", transactionId);
            return Result<ContractV1.VoidTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message,
                ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.RefundTransactionResponse>> RefundTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Refund operation initiated: TransactionId={TransactionId}, Amount={Amount}, Reason={Reason}",
                transactionId,
                amount,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Refund failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Determine refund amount (null = full refund)
            var refundAmount = amount ?? transaction.Amount;
            
            // 3. Domain Validation (AddRefund validates status, currency, amount)
            Refund refund;
            try
            {
                refund = transaction.AddRefund(refundAmount, transaction.Currency, reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Refund validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 5. Get Refund Connector
            var refundConnector = _connectorRouter.GetRefundConnector(connectorConfig);
            if (refundConnector == null)
            {
                _logger.LogWarning(
                    "Refund connector not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Refund operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 6. Prepare Router Data
            var refundRequest = new DomainModel.RefundRequest
            {
                TransactionId = transactionId.ToString(),
                Amount = refundAmount,
                Currency = transaction.Currency,
                Reason = reason
            };

            var routerData = PaymentRouterData<DomainModel.RefundRequest, DomainModel.RefundResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: refundRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 7. Call Bank API
            _logger.LogInformation(
                "Calling refund connector: TransactionId={TransactionId}, Amount={Amount}, Connector={Connector}",
                transactionId,
                refundAmount,
                connectorConfig.Connector?.Type);

            var refundResult = await refundConnector.ProcessRefundAsync(routerData, ct);

            // 8. Update Transaction based on Bank Response
            if (refundResult.Response == null || !refundResult.Response.Success)
            {
                var errorCode = refundResult.Response?.Error?.Code ?? "REFUND_FAILED";
                var errorMessage = refundResult.Response?.Error?.Message ?? "Bank refund operation failed";

                // Mark refund as failed
                transaction.MarkRefundFailed(refund.Id, errorCode, errorMessage);

                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogError(
                    "Bank refund failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    errorCode,
                    $"Refund operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 9. Mark refund as completed (Domain Event will be dispatched)
              transaction.MarkRefundCompleted(refund.Id, refundAmount, refundResult.Response.ConnectorRefundId);

            // Calculate and Save Refund Split
            try
            {
                // We need to fetch the original split to calculate the refund split
                // Note: We use the dbContext directly as this is an internal join operation not exposed by generic repo
                var originalSplit = _dbContext.TransactionSplits
                    .FirstOrDefault(s => s.TransactionId == transactionId);

                if (originalSplit != null)
                {
                    var originalResult = new SplitResult(originalSplit.PlatformAmount, originalSplit.SubMerchantAmount, originalSplit.RemainingAmount);
                    var refundSplit = _splitCalculator.CalculateRefund(refundAmount, transaction.Amount, originalResult);

                    // Store as negative values to represent refund/deduction
                    var refundSplitEntity = new TransactionSplit(
                        transaction.Id,
                        -refundSplit.PlatformAmount,
                        -refundSplit.SubMerchantAmount,
                        -refundSplit.RemainingAmount
                    );
                    
                    await _dbContext.TransactionSplits.AddAsync(refundSplitEntity, ct);
                     _logger.LogInformation("Refund split calculated for Transaction {TransactionId}: Platform={Platform}, Sub={Sub}, Rem={Rem}", 
                        transaction.Id, -refundSplit.PlatformAmount, -refundSplit.SubMerchantAmount, -refundSplit.RemainingAmount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating refund split for Transaction {TransactionId}", transaction.Id);
                // Do not fail the refund if split calc fails
            }

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Refund operation completed successfully: TransactionId={TransactionId}, RefundId={RefundId}, Status={Status}",
                transactionId,
                refund.Id,
                transaction.Status);

            // 10. Build Response
            var isFullRefund = transaction.TotalRefundedAmount >= transaction.Amount;
            var statusText = isFullRefund ? "REFUNDED" : "PARTIALLY_REFUNDED";

            return Result<ContractV1.RefundTransactionResponse>.Success(new ContractV1.RefundTransactionResponse
            {
                RefundId = refund.Id.ToString(),
                TransactionId = transactionId.ToString(),
                Amount = new Domain.ValueObjects.Money(refundAmount, transaction.Currency),
                Status = transaction.Status.ToString().ToUpperInvariant(),
                TotalRefunded = transaction.TotalRefundedAmount,
                RemainingAmount = transaction.Amount - transaction.TotalRefundedAmount,
                RefundedAt = refund.UpdatedAt,
                Message = transaction.Status == TransactionStatus.Refunded
                    ? "Full refund completed successfully"
                    : "Partial refund completed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error during refund operation: TransactionId={TransactionId}",
                transactionId);

            return Result<ContractV1.RefundTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                "An unexpected error occurred during refund operation",
                ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.CaptureTransactionResponse>> CaptureTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? currency,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Capture operation initiated: TransactionId={TransactionId}, Amount={Amount}, Currency={Currency}, Reason={Reason}",
                transactionId,
                amount,
                currency,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Capture failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Determine capture amount and currency (null amount = full capture)
            var captureAmount = amount ?? (transaction.Amount - transaction.TotalCapturedAmount);
            var captureCurrency = currency ?? transaction.Currency;

            // 3. Domain Validation (AddCapture validates status, expiration, currency, amount)
            Capture capture;
            try
            {
                capture = transaction.AddCapture(captureAmount, captureCurrency, reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Capture validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }


            // 5. Get Pre-Auth Connector
            IPreAuthConnector preAuthConnector;
            try
            {
                preAuthConnector = _connectorRouter.GetPreAuthConnector(connectorConfig);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Capture connector not available: TransactionId={TransactionId}, Connector={Connector}, Error={Error}",
                    transactionId,
                    connectorConfig.Connector?.Type,
                    ex.Message);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Capture operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 6. Prepare Router Data for Capture
            var captureRequest = new DomainModel.CaptureRequest
            {
                // Use ProviderTransactionId if available, fallback to BasketId or TransactionId for backward compatibility
                ProviderTransactionId = transaction.Details?.ProviderTransactionId ?? transaction.BasketId ?? transaction.Id.ToString(),
                Amount = captureAmount,
                Currency = captureCurrency,
                Reason = reason
            };

            var routerData = PaymentRouterData<DomainModel.CaptureRequest, DomainModel.CaptureResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: captureRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 7. Call Bank API for Capture
            _logger.LogInformation(
                "Calling capture connector: TransactionId={TransactionId}, Amount={Amount}, Connector={Connector}",
                transactionId,
                captureAmount,
                connectorConfig.Connector?.Type);

            var captureResult = await preAuthConnector.ProcessCaptureAsync(routerData, ct);

            // 8. Update Transaction based on Bank Response
            if (captureResult.Response == null || !captureResult.Response.Success)
            {
                var errorCode = captureResult.Response?.Error?.Code ?? "CAPTURE_FAILED";
                var errorMessage = captureResult.Response?.Error?.Message ?? "Bank capture operation failed";

                // Mark capture as failed
                transaction.MarkCaptureFailed(capture.Id, errorCode, errorMessage);

                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogError(
                    "Bank capture failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    errorCode,
                    $"Capture operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 9. Mark capture as completed (Domain Event will be dispatched)
            transaction.MarkCaptureCompleted(
                capture.Id, 
                captureAmount, 
                captureResult.Response.ConnectorCaptureId ?? "UNKNOWN");

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);


            _logger.LogInformation(
                "Capture completed successfully: TransactionId={TransactionId}, CaptureId={CaptureId}, Amount={Amount}, Status={Status}",
                transactionId,
                capture.Id,
                captureAmount,
                transaction.Status);

            // 10. Build Response
            return Result<ContractV1.CaptureTransactionResponse>.Success(
                new ContractV1.CaptureTransactionResponse
                {
                    CaptureId = capture.Id.ToString(),
                    TransactionId = transactionId.ToString(),
                    Amount = new Domain.ValueObjects.Money(captureAmount, captureCurrency),
                    Status = transaction.Status.ToString().ToUpperInvariant(),
                    TotalCaptured = transaction.TotalCapturedAmount,
                    RemainingAmount = transaction.Amount - transaction.TotalCapturedAmount,
                    CapturedAt = capture.CompletedAt,
                    Message = transaction.Status == TransactionStatus.Completed
                        ? "Full capture completed successfully"
                        : "Partial capture completed successfully"
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error during capture operation: TransactionId={TransactionId}",
                transactionId);

            return Result<ContractV1.CaptureTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                "An unexpected error occurred during capture operation",
                ErrorCategories.SystemError);
        }
    }
    
    /// <summary>
    /// Maps internal error codes to error groups for client-side handling.
    /// </summary>
    private static string? MapErrorCategory(string? errorCode)
    {
        if (string.IsNullOrEmpty(errorCode)) return null;
        
        return errorCode switch
        {
            // Card errors
            "CARD_EXPIRED" or "INVALID_CARD" or "LOST_CARD" or "STOLEN_CARD" 
                or "INSUFFICIENT_FUNDS" or "PAYMENT_DECLINED" => "CARD_ERROR",
            
            // Validation errors
            "INVALID_REQUEST" or "VALIDATION_ERROR" or "INVALID_AMOUNT" 
                or "INVALID_CURRENCY" => "VALIDATION_ERROR",
            
            // Fraud errors
            "FRAUD_DETECTED" or "HIGH_RISK" or "BLOCKED_CARD" => "FRAUD_ERROR",
            
            // Connector/Bank errors
            "CONNECTOR_ERROR" or "BANK_ERROR" or "TIMEOUT" => "CONNECTOR_ERROR",
            
            // System errors
            "SYSTEM_ERROR" or "CONFIGURATION_ERROR" => "SYSTEM_ERROR",
            
            _ => "UNKNOWN"
        };
    }
}


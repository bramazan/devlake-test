using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using AddressVO = Payment.Domain.ValueObjects.AddressInfo;

using ContractV1 = Payment.Contract.V1.Payments;
using DomainModel = Payment.Domain.Models;

namespace Payment.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly IConnectorRouter _connectorRouter;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<Merchant> _merchantRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IConnectorRouter connectorRouter,
        IRepository<Transaction> transactionRepository,
        IRepository<Merchant> merchantRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IAppDbContext dbContext,
        ILogger<PaymentService> logger)
    {
        _connectorRouter = connectorRouter;
        _transactionRepository = transactionRepository;
        _merchantRepository = merchantRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<ContractV1.PaymentResponse>> ProcessPaymentAsync(ContractV1.PaymentRequest request, CancellationToken ct = default)
    {
        try
        {
            // 1. Validate Request & Merchant
            if (!Guid.TryParse(request.MerchantId, out var merchantId))
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.InvalidRequest, "Invalid MerchantId format", ErrorCategories.Validation);
            }

            var merchant = await _merchantRepository.GetByIdAsync(merchantId, ct);
            if (merchant == null || !merchant.IsActive)
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.MerchantNotFound, "Merchant not found or inactive", ErrorCategories.Validation);
            }

            // 2. Idempotency Check
            if (!string.IsNullOrEmpty(request.TransactionId))
            {
                // TODO: Implement proper idempotency check
            }

            // 3. Routing (Select Connector)
            var connectorConfigs = await _connectorConfigRepository.GetAllAsync(ct);
            var connectorConfig = connectorConfigs.FirstOrDefault(c => c.IsActive);

            if (connectorConfig == null)
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.ConfigurationError, "No active connector configuration found", ErrorCategories.SystemError);
            }

            // 4. Create Transaction Entity (Initial State)
            var transaction = new Transaction(
                merchantId: merchant.Id,
                connectorConfigId: connectorConfig.ConfigurationId,
                orderId: request.Order?.Id ?? Guid.NewGuid().ToString(),
                amount: request.Amount.Amount,
                currency: request.Amount.Currency,
                operationType: OperationType.Sale,
                paymentType: PaymentType.Non3D,
                paymentMethod: PaymentMethod.CreditCard,
                installmentCount: request.Installment,
                externalId: request.TransactionId
            );

            if (request.Customer != null)
            {
                var buyer = new Buyer(
                    transaction.Id,
                    request.Customer.Name ?? "Unknown",
                    "", // Surname
                    request.Customer.Email ?? "unknown@example.com",
                    request.Customer.Phone,
                    request.Customer.Id,
                    "tr-TR"
                );
                transaction.SetBuyer(buyer);
            }

            if (request.BillingAddress != null)
            {
                var addressInfo = new AddressVO(
                    request.BillingAddress.City ?? "Unknown",
                    null, // District not in request
                    request.BillingAddress.Country ?? "TUR",
                    null, // PostalCode not in request
                    request.BillingAddress.Address ?? "Unknown"
                );

                var billingAddress = new Address(
                    AddressType.Billing,
                    request.BillingAddress.ContactName ?? "Unknown",
                    addressInfo
                );
                transaction.SetBillingAddress(billingAddress);
            }

            await _transactionRepository.AddAsync(transaction, ct);
            await _dbContext.SaveChangesAsync(ct);

            // 5. Prepare Router Data
            // Map Contract Request to Domain Request
            var domainRequest = new DomainModel.PaymentRequest
            {
                TransactionId = request.TransactionId,
                MerchantId = request.MerchantId,
                Amount = request.Amount,
                Installment = request.Installment,
                Card = new DomainModel.CardInfo
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                },
                Buyer = request.Customer != null ? new DomainModel.BuyerInfo
                {
                    Id = request.Customer.Id,
                    Name = request.Customer.Name,
                    Email = request.Customer.Email,
                    Phone = request.Customer.Phone,
                    Ip = request.Customer.Ip
                } : null,
                // Map other fields as needed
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
                transaction.MarkAsCompleted(transaction.Amount);
            }
            else
            {
                transaction.MarkAsFailed(
                    resultData.Response?.Error?.Code ?? "UNKNOWN_ERROR",
                    resultData.Response?.Error?.Message ?? "Payment failed"
                );
            }

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            // 9. Return Response
            if (resultData.Response != null)
            {
                var contractResponse = new ContractV1.PaymentResponse
                {
                    IsSuccess = resultData.Response.IsSuccess,
                    TransactionId = transaction.Id.ToString(),
                };
                
                if (!resultData.Response.IsSuccess)
                {
                    contractResponse.Error = new ContractV1.PaymentError
                    {
                        Code = resultData.Response.Error?.Code ?? "UNKNOWN",
                        Message = resultData.Response.Error?.Message ?? "Unknown error"
                    };
                }
                
                return Result<ContractV1.PaymentResponse>.Success(contractResponse);
            }
            else
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.PaymentFailed, "No response from connector", ErrorCategories.ConnectorError);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment");
            return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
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
                 Code = transaction.ErrorCode ?? "UNKNOWN",
                 Message = transaction.ErrorMessage ?? "Failed"
             };
        }

        return Result<ContractV1.PaymentResponse>.Success(response);
    }
}

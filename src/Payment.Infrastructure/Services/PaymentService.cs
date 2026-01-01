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
using Microsoft.Extensions.Caching.Memory;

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
    private readonly Microsoft.Extensions.Caching.Memory.IMemoryCache _memoryCache;
    private readonly ICardService _cardService;

    public PaymentService(
        IPaymentRouter paymentRouter,
        IConnectorRouter connectorRouter,
        IRepository<Transaction> transactionRepository,
        IRepository<Merchant> merchantRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IAppDbContext dbContext,
        ISplitCalculator splitCalculator,
        ILogger<PaymentService> logger,
        Microsoft.Extensions.Caching.Memory.IMemoryCache memoryCache,
        ICardService cardService)
    {
        _paymentRouter = paymentRouter;
        _connectorRouter = connectorRouter;
        _transactionRepository = transactionRepository;
        _merchantRepository = merchantRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _dbContext = dbContext;
        _splitCalculator = splitCalculator;
        _logger = logger;
        _memoryCache = memoryCache;
        _cardService = cardService;
    }

    public async Task<Result<ContractV1.PaymentResponse>> ProcessPaymentAsync(ContractV1.PaymentContractRequest request, CancellationToken ct = default)
    {
        try
        {
            // 1. Validate Request & Merchant
            if (!Guid.TryParse(request.MerchantId, out var merchantId))
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.InvalidRequest, "Invalid MerchantId format", ErrorCategories.Validation);
            }

            var merchant = await _dbContext.Merchants
                .FirstOrDefaultAsync(m => m.Id == merchantId, ct);

            if (merchant == null || !merchant.IsActive)
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.MerchantNotFound, "Merchant not found or inactive", ErrorCategories.Validation);
            }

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
            
            var maskedPan = pan.Length > 10 
                ? $"{pan[..6]}******{cardEntity.Last4}" 
                : pan;

            // 3. Routing (Select Connector)
            var routingResult = await _paymentRouter.GetRoutesAsync(
                pan.Length >= 6 ? pan[..6] : "", 
                request.Amount.Amount, 
                request.Amount.Currency, 
                merchant.Id.ToString(), 
                ct);

            if (!routingResult.IsSuccess || routingResult.Value == null || !routingResult.Value.Any())
            {
                return Result<ContractV1.PaymentResponse>.Failure(
                    ErrorCodes.ConfigurationError, 
                    routingResult.Error ?? "No suitable route found for this transaction", 
                    ErrorCategories.SystemError);
            }

            var targetConnectorCode = routingResult.Value.First();
            _logger.LogInformation("Routing selected target connector code: {TargetConnectorCode}", targetConnectorCode);
            
            // Get active connector configurations
            var connectorConfigs = await _connectorConfigRepository.GetAllAsync(ct);
            var activeConfigs = connectorConfigs.Where(c => c.IsActive).ToList();
            
            // Get all connectors and create a lookup dictionary
            var allConnectors = await _dbContext.Connectors.ToListAsync(ct);
            var connectorLookup = allConnectors.ToDictionary(c => c.Id);
            
            // Find matching connector config
            var connectorConfig = activeConfigs.FirstOrDefault(c => 
            {
                if (connectorLookup.TryGetValue(c.ConnectorId, out var connector))
                {
                    return connector.Name == targetConnectorCode;
                }
                return false;
            }) ?? activeConfigs.FirstOrDefault(); // Fallback

            if (connectorConfig != null)
            {
                 _logger.LogInformation("Selected config: {ConfigName} (ID: {ConfigId}) for Connector: {ConnectorId}", connectorConfig.Name, connectorConfig.Id, connectorConfig.ConnectorId);
            }
            else
            {
                 _logger.LogWarning("No config selected even after fallback. Active configs count: {Count}", activeConfigs.Count);
            }

            if (connectorConfig == null)
            {
                return Result<ContractV1.PaymentResponse>.Failure(ErrorCodes.ConfigurationError, "No active connector configuration found for the selected route", ErrorCategories.SystemError);
            }

            // 4. Create Transaction Entity (Initial State)
            var transaction = new Transaction(
                merchantId: merchant.Id,
                connectorConfigId: connectorConfig.Id,
                basketId: request.BasketId,
                amount: request.Amount.Amount,
                currency: request.Amount.Currency,
                operationType: OperationType.Sale,
                paymentType: PaymentType.Card,
                installmentCount: (short)request.Installment,
                is3DSecure: false,
                externalId: request.ExternalId,
                bankCode: connectorConfig.Connector?.Bank?.Code,
                maskedCardNumber: maskedPan,
                cardBrand: cardEntity.CardBrand ?? CardBrand.Other,
                cardHolderName: cardEntity.HolderName ?? "",
                description: request.Description
            );

            // Create buyer if provided (optional - for fraud detection)
            if (request.Buyer != null)
            {
                var buyer = new Buyer(
                    email: request.Buyer.Email,
                    phone: request.Buyer.Phone,
                    ipAddress: request.Buyer.IpAddress,
                    transactionId: transaction.Id,
                    externalBuyerId: request.Buyer.Id,
                    name: request.Buyer.Name,
                    surname: request.Buyer.Surname,
                    identityNumber: request.Buyer.IdentityNumber
                );
                
                // Add billing address if provided
                if (request.BillingAddress != null)
                {
                    var billingAddress = new Address(
                        AddressType.Billing,
                        request.BillingAddress.City ?? "34", // Default Istanbul
                        request.BillingAddress.Address ?? "Unknown",
                        request.BillingAddress.ContactName,
                        request.BillingAddress.PostalCode
                    );
                    _dbContext.Addresses.Add(billingAddress);
                    buyer.SetBillingAddress(billingAddress);
                }
                
                // Add shipping address if provided
                if (request.ShippingAddress != null)
                {
                    var shippingAddress = new Address(
                        AddressType.Shipping,
                        request.ShippingAddress.City ?? "34",
                        request.ShippingAddress.Address ?? "Unknown",
                        request.ShippingAddress.ContactName,
                        request.ShippingAddress.PostalCode
                    );
                    _dbContext.Addresses.Add(shippingAddress);
                    buyer.SetShippingAddress(shippingAddress);
                }
                
                _dbContext.Buyers.Add(buyer);
                transaction.SetBuyer(buyer);
            }
            
            // Add basket items if provided (optional - for fraud detection/analytics)
            if (request.BasketItems?.Any() == true)
            {
                foreach (var item in request.BasketItems)
                {
                    var basketItem = new BasketItem(
                        transactionId: transaction.Id,
                        name: item.Name,
                        price: item.Price,
                        quantity: (short)item.Quantity,
                        externalId: item.Id
                    );
                    _dbContext.BasketItems.Add(basketItem);
                }
            }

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
            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                    ErrorCodes.TransactionNotFound, 
                    "Transaction not found", 
                    ErrorCategories.NotFound);
            }

            // 2. Validate Transaction Status (must be Created or Processing)
            if (transaction.Status != TransactionStatus.Created && 
                transaction.Status != TransactionStatus.Processing)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                    ErrorCodes.InvalidStatus, 
                    $"Cannot init 3DS for transaction in status {transaction.Status}", 
                    ErrorCategories.Validation);
            }

            // 3. Generate 3DS Session ID
            var threeDSessionId = Guid.NewGuid().ToString("N");
            
            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError, 
                    "Connector configuration not found", 
                    ErrorCategories.SystemError);
            }

            // 5. Get Connector
            var connector = _connectorRouter.GetConnector(connectorConfig);

            // 6. Build 3DS Init Request
            // Use the original callbackUrl from portal if provided (absolute URL), otherwise internal relative
            var callbackUrl = !string.IsNullOrEmpty(request.CallbackUrl) 
                ? request.CallbackUrl 
                : $"/api/v1/3ds/callback/{threeDSessionId}";
            
            var threeDInitRequest = new DomainModel.ThreeDSecure.ThreeDSecureInitRequest
            {
                Amount = transaction.Amount,
                Currency = transaction.Currency,
                InstallmentCount = transaction.InstallmentCount,
                CallbackUrl = callbackUrl,
                CancelUrl = request.CancelUrl ?? callbackUrl,
                OrderId = transaction.BasketId ?? transaction.Id.ToString(),
                Card = request.Card != null ? new DomainModel.CardInfo 
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                } : null
            };

            var routerData = PaymentRouterData<DomainModel.ThreeDSecure.ThreeDSecureInitRequest, DomainModel.ThreeDSecure.ThreeDSecureInitResponse>.Create(
                flowId: threeDSessionId,
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: threeDInitRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // Pass TransactionId for logging/decorators
            routerData.ConnectorMetadata["TransactionId"] = transactionId.ToString();

            // 7. Call Connector Initialize3DSecureAsync
            _logger.LogInformation("3DS Init started: TransactionId={TransactionId}, Connector={Connector}", 
                transactionId, connector.ConnectorName);

            var resultData = await connector.Initialize3DSecureAsync(routerData, ct);

            // 8. Check result
            if (resultData.Response == null || !resultData.Response.Success)
            {
                var errorCode = resultData.Response?.ErrorCode ?? "INIT_FAILED";
                var errorMessage = resultData.Response?.ErrorMessage ?? "3DS initialization failed";

                _logger.LogError("3DS Init failed: TransactionId={TransactionId}, Error={Error}", 
                    transactionId, errorMessage);

                return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                    errorCode, 
                    errorMessage, 
                    ErrorCategories.ConnectorError);
            }

            // 9. Update Transaction with 3DS Session
            transaction.InitThreeDS(threeDSessionId);
            


            
            // To be safe regarding 'transaction.Details' being null even after Add, 
            // we should probably fetch it again or use the reference if we just added it.
            // Simplified approach:
            var currentDetails = transaction.Details;
            if (currentDetails == null)
            {
                currentDetails = TransactionDetails.Create(transaction.Id);
                _dbContext.TransactionDetails.Add(currentDetails);
            }
            
            if (resultData.ConnectorMetadata.TryGetValue("RequestHash", out var requestHashObj) && requestHashObj is string requestHash)
            {
                // Create details if not exists
                if (transaction.Details == null)
                {
                    var details = TransactionDetails.Create(transaction.Id);
                    details.SetRequestHash(requestHash);
                    _dbContext.TransactionDetails.Add(details);
                }
                else 
                {
                     transaction.Details.SetRequestHash(requestHash);
                }
            }
            
            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("3DS Init completed: TransactionId={TransactionId}, SessionId={SessionId}, Method={Method}", 
                transactionId, threeDSessionId, resultData.Response.Method);

            // 10. Return Response
            var expiresAt = DateTime.UtcNow.AddMinutes(5);
            
            return Result<ContractV1.InitThreeDSecureResponse>.Success(new ContractV1.InitThreeDSecureResponse
            {
                Success = true,
                ThreeDSessionId = threeDSessionId,
                Method = resultData.Response.Method.ToString(),
                RedirectUrl = resultData.Response.RedirectUrl,
                HtmlContent = resultData.Response.HtmlContent,
                ExpiresAt = expiresAt
            });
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
            // 1. Validate Request & Merchant
            if (!Guid.TryParse(request.MerchantId, out var merchantId))
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.InvalidRequest, "Invalid MerchantId format", ErrorCategories.Validation);
            }

            var merchant = await _dbContext.Merchants
                .FirstOrDefaultAsync(m => m.Id == merchantId, ct);

            if (merchant == null || !merchant.IsActive)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.MerchantNotFound, "Merchant not found or inactive", ErrorCategories.Validation);
            }

            // 2. Select Connector (Routing)
            var pan = request.Card?.Number ?? "";
            var routingResult = await _paymentRouter.GetRoutesAsync(
                pan.Length >= 6 ? pan[..6] : "", 
                request.Amount.Amount, 
                request.Amount.Currency, 
                merchant.Id.ToString(), 
                ct);

            if (!routingResult.IsSuccess || routingResult.Value == null || !routingResult.Value.Any())
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError, 
                    routingResult.Error ?? "No suitable route found for this transaction", 
                    ErrorCategories.SystemError);
            }

            var targetConnectorCode = routingResult.Value.First();
            
            // Get active connector configurations
            var connectorConfigs = await _connectorConfigRepository.GetAllAsync(ct);
            var activeConfigs = connectorConfigs.Where(c => c.IsActive).ToList();
            
            var allConnectors = await _dbContext.Connectors.ToListAsync(ct);
            var connectorLookup = allConnectors.ToDictionary(c => c.Id);
            
            var connectorConfig = activeConfigs.FirstOrDefault(c => 
            {
                if (connectorLookup.TryGetValue(c.ConnectorId, out var connector))
                {
                    return connector.Name == targetConnectorCode;
                }
                return false;
            }) ?? activeConfigs.FirstOrDefault();

            if (connectorConfig == null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.ConfigurationError, "No active connector configuration found for the selected route", ErrorCategories.SystemError);
            }

             // 3. Get or Create Card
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

            var maskedPan = pan.Length > 10 ? $"{pan[..6]}******{cardEntity.Last4}" : pan;

            // Notice: is3DSecure: true
            var transaction = new Transaction(
                merchantId: merchant.Id,
                connectorConfigId: connectorConfig.Id,
                basketId: request.BasketId,
                amount: request.Amount.Amount,
                currency: request.Amount.Currency,
                operationType: OperationType.Sale,
                paymentType: PaymentType.Card,
                installmentCount: (short)request.Installment,
                is3DSecure: true, 
                externalId: request.ExternalId,
                bankCode: connectorConfig.Connector?.Bank?.Code,
                maskedCardNumber: maskedPan,
                cardBrand: cardEntity.CardBrand ?? CardBrand.Other,
                cardHolderName: cardEntity.HolderName ?? "",
                description: request.Description
            );
            
            // Populate Buyer, Address, Basket Items if needed (copying logic from ProcessPaymentAsync)
            // For brevity, assuming similar logic as ProcessPaymentAsync is needed here to persist full data.
            // ... (We skip detailed Buyer mapping here for now to fit the response size, but in prod code it should be reused)
            
            // Create buyer if provided (optional - for fraud detection)
            if (request.Buyer != null)
            {
                var buyer = new Buyer(
                    email: request.Buyer.Email,
                    phone: request.Buyer.Phone,
                    ipAddress: request.Buyer.IpAddress,
                    transactionId: transaction.Id,
                    externalBuyerId: request.Buyer.Id,
                    name: request.Buyer.Name,
                    surname: request.Buyer.Surname,
                    identityNumber: request.Buyer.IdentityNumber
                );
                
                // Add billing address if provided
                if (request.BillingAddress != null)
                {
                    var billingAddress = new Address(
                        AddressType.Billing,
                        request.BillingAddress.City ?? "34", // Default Istanbul
                        request.BillingAddress.Address ?? "Unknown",
                        request.BillingAddress.ContactName,
                        request.BillingAddress.PostalCode
                    );
                    _dbContext.Addresses.Add(billingAddress);
                    buyer.SetBillingAddress(billingAddress);
                }
                
                // Add shipping address if provided
                if (request.ShippingAddress != null)
                {
                    var shippingAddress = new Address(
                        AddressType.Shipping,
                        request.ShippingAddress.City ?? "34",
                        request.ShippingAddress.Address ?? "Unknown",
                        request.ShippingAddress.ContactName,
                        request.ShippingAddress.PostalCode
                    );
                    _dbContext.Addresses.Add(shippingAddress);
                    buyer.SetShippingAddress(shippingAddress);
                }
                
                _dbContext.Buyers.Add(buyer);
                transaction.SetBuyer(buyer);
            }
            
            // Add basket items if provided (optional - for fraud detection/analytics)
            if (request.BasketItems?.Any() == true)
            {
                foreach (var item in request.BasketItems)
                {
                    var basketItem = new BasketItem(
                        transactionId: transaction.Id,
                        name: item.Name,
                        price: item.Price,
                        quantity: (short)item.Quantity,
                        externalId: item.Id
                    );
                    _dbContext.BasketItems.Add(basketItem);
                }
            }
            
            await _transactionRepository.AddAsync(transaction, ct);
            await _dbContext.SaveChangesAsync(ct);

            // Store Card Data in Cache for Complete Step (TTL 10 mins)
            if (request.Card != null)
            {
                var cacheKey = $"card_{transaction.Id}";
                var cardInfo = new DomainModel.CardInfo
                {
                    Number = request.Card.Number,
                    HolderName = request.Card.HolderName,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                };
                _memoryCache.Set(cacheKey, cardInfo, TimeSpan.FromMinutes(10));
            }

            // 4. Initialize 3D Secure
            // Instead of calling the other method, we can reuse logic, but we need to pass CARD info which standard InitRequest has now.
            var initRequest = new ContractV1.InitThreeDSecureRequest
            {
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl,
                Card = request.Card // Pass the full card info
            };
            
            return await InitThreeDSecureAsync(transaction.Id, initRequest, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3D payment");
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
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
            _logger.LogInformation("3DS Callback processing: SessionId={SessionId}, mdStatus={MdStatus}", 
                sessionId, mdStatus);

            // 1. Find Transaction by session Id (stored as external lookup via transaction Id or callback correlation)
            // Since ThreeDSessionId was removed, we use direct transaction lookup or a correlation table
            var transaction = await _dbContext.Transactions
                .Include(t => t.Details)
                .FirstOrDefaultAsync(t => t.Id.ToString() == sessionId || t.BasketId == sessionId, ct);

            if (transaction == null)
            {
                _logger.LogWarning("3DS Callback failed: Session not found. SessionId={SessionId}", sessionId);
                return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(
                    ErrorCodes.SessionNotFound,
                    "3DS session not found",
                    ErrorCategories.NotFound);
            }

            // 2. Session expiry check (5 min from created)
            var expiryTime = transaction.CreatedAt.AddMinutes(5);
            if (DateTime.UtcNow > expiryTime)
            {
                _logger.LogWarning("3DS Callback failed: Session expired. SessionId={SessionId}", sessionId);
                transaction.MarkAsFailed("SESSION_EXPIRED", "3DS session has expired");
                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                return Result<ContractV1.ThreeDSecureCallbackResult>.Success(new ContractV1.ThreeDSecureCallbackResult
                {
                    Success = false,
                    TransactionId = transaction.Id.ToString(),
                    ErrorCode = "SESSION_EXPIRED",
                    ErrorMessage = "3DS session has expired",
                    RedirectUrl = "/payment/error" // Default error page
                });
            }

            // 3. Check transaction not already processed (should be Processing)
            if (transaction.Status != TransactionStatus.Processing)
            {
                _logger.LogWarning("3DS Callback failed: Already processed. SessionId={SessionId}, Status={Status}", 
                    sessionId, transaction.Status);
                return Result<ContractV1.ThreeDSecureCallbackResult>.Success(new ContractV1.ThreeDSecureCallbackResult
                {
                    Success = false,
                    TransactionId = transaction.Id.ToString(),
                    ErrorCode = "ALREADY_PROCESSED",
                    ErrorMessage = "3DS callback already processed",
                    RedirectUrl = "/payment/error"
                });
            }

            // 4. Get Connector and verify callback
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            var connector = _connectorRouter.GetConnector(connectorConfig);

            var callbackData = new DomainModel.ThreeDSecure.ThreeDSecureCallbackData
            {
                TransactionId = transaction.Id.ToString(),
                MdStatus = mdStatus!,
                Cavv = cavv!,
                Eci = eci!,
                Xid = xid!,
                Hash = hash!
            };

            var verificationResult = await connector.Verify3DSecureCallbackAsync(callbackData, ct);

            // 5. Set 3DS data on transaction details
            if (transaction.Details != null)
            {
                var safeMdStatus = mdStatus?.Length > 1 ? mdStatus.Substring(0, 1) : mdStatus;
                transaction.Details.SetThreeDSecureData(cavv, eci, xid, safeMdStatus);
            }

            // 6. Update transaction status based on mdStatus
            bool isSuccessful = mdStatus == "1" && verificationResult.IsValid;

            if (isSuccessful)
            {
                transaction.MarkAsAuthorized();
                _logger.LogInformation("3DS Callback completed successfully: TransactionId={TransactionId}", 
                    transaction.Id);
            }
            else
            {
                var errorCode = verificationResult.ErrorMessage ?? "3DS_VERIFICATION_FAILED";
                var errorMessage = $"3DS verification failed. mdStatus={mdStatus}";
                transaction.MarkAsFailed(errorCode, errorMessage);
                _logger.LogWarning("3DS Callback failed: TransactionId={TransactionId}, mdStatus={mdStatus}", 
                    transaction.Id, mdStatus);
            }

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ContractV1.ThreeDSecureCallbackResult>.Success(new ContractV1.ThreeDSecureCallbackResult
            {
                Success = isSuccessful,
                TransactionId = transaction.Id.ToString(),
                ErrorCode = isSuccessful ? null : "3DS_FAILED",
                ErrorMessage = isSuccessful ? null : "3DS verification failed",
                RedirectUrl = "/payment/result" // Default result page - merchant should configure
            });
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
            _logger.LogInformation("3DS Complete started: TransactionId={TransactionId}", transactionId);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                return Result<ContractV1.Complete3DSecureResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Validate Transaction Status (must be ThreeDCompleted)
            if (transaction.Status != TransactionStatus.Authorized)
            {
                // Check if already completed (idempotency)
                if (transaction.Status == TransactionStatus.Completed)
                {
                    _logger.LogInformation("3DS Complete already processed: TransactionId={TransactionId}", transactionId);
                    return Result<ContractV1.Complete3DSecureResponse>.Success(new ContractV1.Complete3DSecureResponse
                    {
                        TransactionId = transaction.Id,
                        Status = "Completed",
                        Message = "Payment already completed",
                        ProvisionCode = null, // Already completed, no provision code stored
                        CompletedAt = transaction.UpdatedAt ?? DateTime.UtcNow
                    });
                }

                return Result<ContractV1.Complete3DSecureResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    $"Transaction is not in ThreeDCompleted status. Current: {transaction.Status}",
                    ErrorCategories.Validation);
            }

            // 3. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.Complete3DSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 4. Get Connector
            var connector = _connectorRouter.GetConnector(connectorConfig);

            // 5. Build 3DS Complete Request
            var completeRequest = new DomainModel.ThreeDSecure.ThreeDSecureCompleteRequest
            {
                ThreeDSessionId = transaction.Id.ToString(),
                TransactionId = transaction.Id.ToString(),
                Amount = transaction.Amount,
                Currency = transaction.Currency,
                CallbackParameters = new Dictionary<string, string>
                {
                    ["Cavv"] = transaction.Details?.Cavv ?? "",
                    ["Eci"] = transaction.Details?.Eci ?? "",
                    ["Xid"] = transaction.Details?.Xid ?? "",
                    ["MdStatus"] = transaction.Details?.MdStatus ?? ""
                }
            };

            // Retrieve Card Data from Cache
            var cacheKey = $"card_{transaction.Id}";
            if (_memoryCache.TryGetValue(cacheKey, out DomainModel.CardInfo? cachedCardInfo) && cachedCardInfo != null)
            {
                completeRequest.Card = cachedCardInfo;
            }
            else
            {
                _logger.LogWarning("Complete3DSecure: Card data not found in cache for Transaction {TransactionId}. 3D Complete may fail.", transactionId);
            }

            var routerData = PaymentRouterData<DomainModel.ThreeDSecure.ThreeDSecureCompleteRequest, DomainModel.PaymentResponse>.Create(
                flowId: transaction.Id.ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: completeRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 6. Execute 3DS Complete (Provision / Capture)
            _logger.LogInformation("3DS Complete calling connector: TransactionId={TransactionId}, Connector={Connector}",
                transactionId, connector.ConnectorName);

            var resultData = await connector.Complete3DSecureAsync(routerData, ct);

            // 7. Update Transaction based on result
            if (resultData.Response != null && resultData.Response.IsSuccess)
            {
                transaction.MarkAsCompleted();

                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogInformation("3DS Complete succeeded: TransactionId={TransactionId}, ProvisionCode={ProvisionCode}",
                    transactionId, resultData.Response.ProvisionCode);

                return Result<ContractV1.Complete3DSecureResponse>.Success(new ContractV1.Complete3DSecureResponse
                {
                    TransactionId = transaction.Id,
                    Status = "Completed",
                    Message = "Payment completed successfully",
                    ProvisionCode = resultData.Response.ProvisionCode,
                    CompletedAt = transaction.UpdatedAt ?? DateTime.UtcNow
                });
            }
            else
            {
                var errorCode = resultData.Response?.Error?.Code ?? "COMPLETE_FAILED";
                var errorMessage = resultData.Response?.Error?.Message ?? "3DS completion failed";

                transaction.MarkAsFailed(errorCode, errorMessage);
                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogWarning("3DS Complete failed: TransactionId={TransactionId}, Error={Error}",
                    transactionId, errorMessage);

                return Result<ContractV1.Complete3DSecureResponse>.Failure(
                    errorCode,
                    errorMessage,
                    ErrorCategories.ConnectorError);
            }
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


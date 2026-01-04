using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using DomainCommon = Payment.Domain.Common;
using DomainModel = Payment.Domain.Models;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Service for handling all 3D Secure payment flows.
/// Extracted from PaymentService to follow Single Responsibility Principle.
/// </summary>
public class ThreeDSecureService : IThreeDSecureService
{
    private readonly IConnectorRouter _connectorRouter;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<ThreeDSecureService> _logger;
    private readonly ICardService _cardService;
    private readonly IMerchantContextService _merchantContextService;
    private readonly IConnectorSelectionService _connectorSelectionService;
    private readonly IBuyerManagementService _buyerManagementService;
    private readonly ITransactionBuilderService _transactionBuilderService;

    public ThreeDSecureService(
        IConnectorRouter connectorRouter,
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IAppDbContext dbContext,
        ILogger<ThreeDSecureService> logger,
        ICardService cardService,
        IMerchantContextService merchantContextService,
        IConnectorSelectionService connectorSelectionService,
        IBuyerManagementService buyerManagementService,
        ITransactionBuilderService transactionBuilderService)
    {
        _connectorRouter = connectorRouter;
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _dbContext = dbContext;
        _logger = logger;
        _cardService = cardService;
        _merchantContextService = merchantContextService;
        _connectorSelectionService = connectorSelectionService;
        _buyerManagementService = buyerManagementService;
        _transactionBuilderService = transactionBuilderService;
    }

    /// <inheritdoc />
    public async Task<DomainCommon.Result<InitThreeDSecureResponse>> InitializeAsync(
        InitThreeDSecureRequest request, 
        CancellationToken ct = default)
    {
        try
        {
            // 1. Load Transaction
            if (!Guid.TryParse(request.TransactionId, out var transactionId))
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    ErrorCodes.InvalidRequest,
                    "Invalid transaction ID format");
            }

            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    ErrorCodes.TransactionNotFound, 
                    "Transaction not found");
            }

            // 2. Validate Transaction Status (must be Created or Processing)
            if (transaction.Status != TransactionStatus.Created && 
                transaction.Status != TransactionStatus.Processing)
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    ErrorCodes.InvalidStatus, 
                    $"Cannot init 3DS for transaction in status {transaction.Status}");
            }

            // 3. Generate 3DS Session ID
            var threeDSessionId = Guid.NewGuid().ToString("N");
            
            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError, 
                    "Connector configuration not found");
            }

            // 5. Get Connector
            var connector = _connectorRouter.GetConnector(connectorConfig);

            // 6. Build 3DS Init Request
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
                Card = request.Card
            };

            var routerData = PaymentRouterData<DomainModel.ThreeDSecure.ThreeDSecureInitRequest, DomainModel.ThreeDSecure.ThreeDSecureInitResponse>.Create(
                flowId: threeDSessionId,
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: threeDInitRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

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

                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    errorCode, 
                    errorMessage);
            }

            // 9. Update Transaction with 3DS Session
            transaction.InitThreeDS(threeDSessionId);
            
            var currentDetails = transaction.Details;
            if (currentDetails == null)
            {
                currentDetails = TransactionDetails.Create(transaction.Id);
                _dbContext.TransactionDetails.Add(currentDetails);
            }
            
            if (resultData.ConnectorMetadata.TryGetValue("RequestHash", out var requestHashObj) && requestHashObj is string requestHash)
            {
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
            return DomainCommon.Result<InitThreeDSecureResponse>.Success(new InitThreeDSecureResponse
            {
                Success = true,
                ThreeDSessionId = threeDSessionId,
                Method = resultData.Response.Method,
                RedirectUrl = resultData.Response.RedirectUrl,
                HtmlContent = resultData.Response.HtmlContent,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3DS for transaction {TransactionId}", request.TransactionId);
            return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                ErrorCodes.SystemError, 
                ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<DomainCommon.Result<InitThreeDSecureResponse>> Init3DPaymentAsync(
        Init3DPaymentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            // 1. Validate & Get Merchant
            var merchantResult = await _merchantContextService.GetAndValidateMerchantAsync(request.MerchantId, ct);
            if (!merchantResult.IsSuccess || merchantResult.Value == null)
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    merchantResult.ErrorCode ?? ErrorCodes.MerchantNotFound,
                    merchantResult.Error ?? "Merchant validation failed");
            }
            var merchant = merchantResult.Value;

            // 2. Get or Create Card
            var pan = request.Card?.Number ?? "";

            short.TryParse(request.Card?.ExpireMonth, out var expMonth);
            short.TryParse(request.Card?.ExpireYear, out var expYear);

            var cardEntity = await _cardService.CreateCardInstanceAsync(
                pan,
                request.Card?.HolderName ?? "",
                expMonth,
                expYear,
                request.BuyerId,
                ct
            );

            await _cardService.SaveCardAsync(cardEntity, ct);

            var maskedPan = _cardService.MaskPan(pan, cardEntity.Last4);

            // 3. Select Connector
            var binNumber = pan.Length >= 6 ? pan[..6] : "";
            var connectorResult = await _connectorSelectionService.SelectConnectorConfigAsync(
                binNumber,
                request.Amount.Amount,
                request.Amount.Currency,
                merchant.Id.ToString(),
                ct);

            if (!connectorResult.IsSuccess || connectorResult.Value == null)
            {
                return DomainCommon.Result<InitThreeDSecureResponse>.Failure(
                    connectorResult.ErrorCode ?? ErrorCodes.NoConnectorAvailable,
                    connectorResult.Error ?? "Connector selection failed");
            }
            var connectorConfig = connectorResult.Value;

            // 4. Build Transaction (is3DSecure: true)
            var transaction = _transactionBuilderService.BuildTransaction(
                merchant.Id,
                connectorConfig.Id,
                request,
                cardEntity,
                maskedPan,
                connectorConfig.Connector?.Bank?.Code,
                is3DSecure: true
            );

            // 5. Create Buyer with Addresses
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

            // 6. Add Basket Items
            await _transactionBuilderService.AddBasketItemsAsync(transaction, request.BasketItems, ct);

            await _transactionRepository.AddAsync(transaction, ct);
            await _dbContext.SaveChangesAsync(ct);

            // 7. Initialize 3D Secure
            var initRequest = new InitThreeDSecureRequest
            {
                TransactionId = transaction.Id.ToString(),
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl,
                Card = request.Card
            };

            return await InitializeAsync(initRequest, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3D payment");
            return DomainCommon.Result<InitThreeDSecureResponse>.Failure(ErrorCodes.SystemError, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<DomainCommon.Result<Complete3DSecureResponse>> ProcessCallbackAsync(
        Complete3DSecureRequest request, 
        CancellationToken ct = default)
    {
        try
        {
            var sessionId = request.SessionId ?? request.TransactionId;
            _logger.LogInformation("3DS Callback processing: SessionId={SessionId}, mdStatus={MdStatus}", 
                sessionId, request.MdStatus);

            // 1. Find Transaction by session Id
            var transaction = await _dbContext.Transactions
                .Include(t => t.Details)
                .FirstOrDefaultAsync(t => t.Id.ToString() == sessionId || t.BasketId == sessionId, ct);

            if (transaction == null)
            {
                _logger.LogWarning("3DS Callback failed: Session not found. SessionId={SessionId}", sessionId);
                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.SessionNotFound,
                    "3DS session not found");
            }

            // 2. Session expiry check (5 min from created)
            var expiryTime = transaction.CreatedAt.AddMinutes(5);
            if (DateTime.UtcNow > expiryTime)
            {
                _logger.LogWarning("3DS Callback failed: Session expired. SessionId={SessionId}", sessionId);
                transaction.MarkAsFailed("SESSION_EXPIRED", "3DS session has expired");
                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                return DomainCommon.Result<Complete3DSecureResponse>.Success(new Complete3DSecureResponse
                {
                    Success = false,
                    TransactionId = transaction.Id.ToString(),
                    ErrorCode = "SESSION_EXPIRED",
                    ErrorMessage = "3DS session has expired"
                });
            }

            // 3. Check transaction not already processed
            if (transaction.Status != TransactionStatus.Processing)
            {
                _logger.LogWarning("3DS Callback failed: Already processed. SessionId={SessionId}, Status={Status}", 
                    sessionId, transaction.Status);
                return DomainCommon.Result<Complete3DSecureResponse>.Success(new Complete3DSecureResponse
                {
                    Success = false,
                    TransactionId = transaction.Id.ToString(),
                    ErrorCode = "ALREADY_PROCESSED",
                    ErrorMessage = "3DS callback already processed"
                });
            }

            // 4. Get Connector and verify callback
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found");
            }

            var connector = _connectorRouter.GetConnector(connectorConfig);

            var callbackData = new DomainModel.ThreeDSecure.ThreeDSecureCallbackData
            {
                TransactionId = transaction.Id.ToString(),
                MdStatus = request.MdStatus ?? "",
                Cavv = request.Cavv ?? "",
                Eci = request.Eci ?? "",
                Xid = request.Xid ?? "",
                Hash = request.Hash ?? ""
            };

            var verificationResult = await connector.Verify3DSecureCallbackAsync(callbackData, ct);

            // 5. Set 3DS data on transaction details
            if (transaction.Details != null)
            {
                var safeMdStatus = request.MdStatus?.Length > 1 ? request.MdStatus.Substring(0, 1) : request.MdStatus;
                transaction.Details.SetThreeDSecureData(request.Cavv, request.Eci, request.Xid, safeMdStatus);
            }

            // 6. Update transaction status based on mdStatus
            bool isSuccessful = request.MdStatus == "1" && verificationResult.IsValid;

            if (isSuccessful)
            {
                transaction.MarkAsAuthorized();
                _logger.LogInformation("3DS Callback completed successfully: TransactionId={TransactionId}", 
                    transaction.Id);
            }
            else
            {
                var errorCode = verificationResult.ErrorMessage ?? "3DS_VERIFICATION_FAILED";
                var errorMessage = $"3DS verification failed. mdStatus={request.MdStatus}";
                transaction.MarkAsFailed(errorCode, errorMessage);
                _logger.LogWarning("3DS Callback failed: TransactionId={TransactionId}, mdStatus={mdStatus}", 
                    transaction.Id, request.MdStatus);
            }

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            return DomainCommon.Result<Complete3DSecureResponse>.Success(new Complete3DSecureResponse
            {
                Success = isSuccessful,
                TransactionId = transaction.Id.ToString(),
                ErrorCode = isSuccessful ? null : "3DS_FAILED",
                ErrorMessage = isSuccessful ? null : "3DS verification failed"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing 3DS callback for session {SessionId}", request.SessionId);
            return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<DomainCommon.Result<Complete3DSecureResponse>> CompleteAsync(
        Complete3DSecureRequest request, 
        CancellationToken ct = default)
    {
        try
        {
            if (!Guid.TryParse(request.TransactionId, out var transactionId))
            {
                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.InvalidRequest,
                    "Invalid transaction ID format");
            }

            _logger.LogInformation("3DS Complete started: TransactionId={TransactionId}", transactionId);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found");
            }

            // 2. Validate Transaction Status (must be Authorized)
            if (transaction.Status != TransactionStatus.Authorized)
            {
                // Check if already completed (idempotency)
                if (transaction.Status == TransactionStatus.Completed)
                {
                    _logger.LogInformation("3DS Complete already processed: TransactionId={TransactionId}", transactionId);
                    return DomainCommon.Result<Complete3DSecureResponse>.Success(new Complete3DSecureResponse
                    {
                        Success = true,
                        TransactionId = transaction.Id.ToString(),
                        Status = "Completed",
                        Message = "Payment already completed",
                        CompletedAt = transaction.UpdatedAt ?? DateTime.UtcNow
                    });
                }

                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    $"Transaction is not in Authorized status. Current: {transaction.Status}");
            }

            // 3. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found");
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
                },
                Card = request.Card
            };

            var routerData = PaymentRouterData<DomainModel.ThreeDSecure.ThreeDSecureCompleteRequest, DomainModel.PaymentResponse>.Create(
                flowId: transaction.Id.ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: completeRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 6. Execute 3DS Complete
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

                return DomainCommon.Result<Complete3DSecureResponse>.Success(new Complete3DSecureResponse
                {
                    Success = true,
                    TransactionId = transaction.Id.ToString(),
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

                return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                    errorCode,
                    errorMessage);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing 3DS for transaction {TransactionId}", request.TransactionId);
            return DomainCommon.Result<Complete3DSecureResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message);
        }
    }
}

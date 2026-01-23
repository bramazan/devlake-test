using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Transactions;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Services.Query;

/// <summary>
/// Ortak işlem sorgulama servisi - tüm banka connectorleri için
/// VoidService pattern'ını takip eder
/// </summary>
public class QueryService : IQueryService
{
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IConnectorRouter _connectorRouter;
    private readonly ILogger<QueryService> _logger;

    public QueryService(
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IConnectorRouter connectorRouter,
        ILogger<QueryService> logger)
    {
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _connectorRouter = connectorRouter;
        _logger = logger;
    }

    public async Task<Result<QueryTransactionResponse>> QueryTransactionAsync(
        Guid transactionId,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Query operation initiated: TransactionId={TransactionId}",
                transactionId);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Query failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<QueryTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<QueryTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 3. Get Connector and verify it supports queries
            var connector = _connectorRouter.GetConnector(connectorConfig);
            if (connector is not IQueryGateway queryConnector)
            {
                _logger.LogWarning(
                    "Query connector not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<QueryTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Query operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 4. Prepare Router Data
            var queryRequest = new QueryRequest
            {
                TransactionId = transactionId.ToString(),
                OrderId = transaction.Details?.ProviderTransactionId // Banka tarafındaki order ID
            };

            var routerData = PaymentRouterData<QueryRequest, QueryResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: queryRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 5. Call Bank API
            _logger.LogInformation(
                "Calling query connector: TransactionId={TransactionId}, Connector={Connector}",
                transactionId,
                connectorConfig.Connector?.Type);
            
            var queryResult = await queryConnector.QueryPaymentAsync(routerData, ct);

            // 6. Transform Response
            if (queryResult.Response == null)
            {
                return Result<QueryTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    "No response from connector",
                    ErrorCategories.ConnectorError);
            }

            var response = TransformToContract(queryResult.Response, transactionId);

            _logger.LogInformation(
                "Query operation completed: TransactionId={TransactionId}, Success={Success}, Status={Status}",
                transactionId,
                queryResult.Response.IsSuccess,
                queryResult.Response.TransactionStatus);

            return Result<QueryTransactionResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error querying transaction {TransactionId}", transactionId);
            return Result<QueryTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message,
                ErrorCategories.SystemError);
        }
    }

    public async Task<Result<QueryTransactionResponse>> QueryByOrderIdAsync(
        string orderId,
        Guid merchantId,
        CancellationToken ct = default)
    {
        // Bu metod ileride geliştirilebilir
        // Şimdilik OrderId ile transaction bulamıyoruz, transaction tablosunda arama gerekir
        _logger.LogWarning("QueryByOrderIdAsync not yet fully implemented: OrderId={OrderId}", orderId);
        
        return Result<QueryTransactionResponse>.Failure(
            ErrorCodes.SystemError,
            "Query by OrderId not yet implemented. Use QueryTransactionAsync with TransactionId instead.",
            ErrorCategories.Validation);
    }

    private static QueryTransactionResponse TransformToContract(QueryResponse response, Guid transactionId)
    {
        return new QueryTransactionResponse
        {
            IsSuccess = response.IsSuccess,
            TransactionId = transactionId.ToString(),
            OrderId = response.OrderId,
            BankTransactionId = response.TransId,
            AuthCode = response.AuthCode,
            HostReference = response.HostReference,
            Status = response.Status,
            TransactionStatus = response.TransactionStatus,
            ChargeType = response.ChargeType,
            ProcReturnCode = response.ProcReturnCode,
            OriginalAmount = response.OriginalAmount,
            CapturedAmount = response.CapturedAmount,
            Amount = response.Amount,
            Currency = response.Currency,
            AuthorizationDate = response.AuthorizationDate,
            CaptureDate = response.CaptureDate,
            TransactionDate = response.TransactionDate,
            SettlementId = response.SettlementId,
            ErrorMessage = response.Error?.Message,
            ErrorCode = response.Error?.Code
        };
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Centralized service for connector configuration selection and routing.
/// Solves N+1 query problem by fetching connector configs with all related data in a single query.
/// </summary>
public class ConnectorSelectionService : IConnectorSelectionService
{
    private readonly IAppDbContext _dbContext;
    private readonly IPaymentRouter _paymentRouter;
    private readonly ILogger<ConnectorSelectionService> _logger;

    public ConnectorSelectionService(
        IAppDbContext dbContext,
        IPaymentRouter paymentRouter,
        ILogger<ConnectorSelectionService> logger)
    {
        _dbContext = dbContext;
        _paymentRouter = paymentRouter;
        _logger = logger;
    }

    public async Task<Result<ConnectorConfiguration>> SelectConnectorConfigAsync(
        string binNumber,
        decimal amount,
        string currency,
        string merchantId,
        CancellationToken ct = default)
    {
        // 1. Get routing decision
        var routingResult = await _paymentRouter.GetRoutesAsync(
            binNumber,
            amount,
            currency,
            merchantId,
            ct);

        if (!routingResult.IsSuccess || routingResult.Value == null || !routingResult.Value.Any())
        {
            _logger.LogWarning(
                "No suitable route found. MerchantId: {MerchantId}, BIN: {BIN}, Amount: {Amount}, Currency: {Currency}",
                merchantId, binNumber, amount, currency);

            return Result<ConnectorConfiguration>.Failure(
                ErrorCodes.ConfigurationError,
                routingResult.Error ?? "No suitable route found for this transaction",
                ErrorCategories.SystemError);
        }

        var targetConnectorCode = routingResult.Value.First();
        _logger.LogInformation(
            "Routing selected connector: {ConnectorCode} for MerchantId: {MerchantId}",
            targetConnectorCode, merchantId);

        // 2. Fetch active connector configurations with all relations in SINGLE query (solves N+1)
        var activeConfigs = await _dbContext.ConnectorConfigurations
            .Include(c => c.Connector)
                .ThenInclude(conn => conn.Bank)
            .Where(c => c.IsActive)
            .ToListAsync(ct);

        if (!activeConfigs.Any())
        {
            _logger.LogError("No active connector configurations found in database");
            return Result<ConnectorConfiguration>.Failure(
                ErrorCodes.ConfigurationError,
                "No active connector configuration found",
                ErrorCategories.SystemError);
        }

        // 3. Find matching connector config (in-memory filter after single DB query)
        var connectorConfig = activeConfigs.FirstOrDefault(c =>
            c.Connector != null && c.Connector.Name == targetConnectorCode);

        // 4. Fallback to first active config if no match
        if (connectorConfig == null)
        {
            _logger.LogWarning(
                "Target connector '{ConnectorCode}' not found, using fallback: {FallbackConnector}",
                targetConnectorCode,
                activeConfigs.First().Connector?.Name);

            connectorConfig = activeConfigs.First();
        }

        _logger.LogInformation(
            "Selected ConnectorConfig: {ConfigName} (ID: {ConfigId}), Connector: {ConnectorName}, Bank: {BankCode}",
            connectorConfig.Name,
            connectorConfig.Id,
            connectorConfig.Connector?.Name,
            connectorConfig.Connector?.Bank?.Code);

        return Result<ConnectorConfiguration>.Success(connectorConfig);
    }
}

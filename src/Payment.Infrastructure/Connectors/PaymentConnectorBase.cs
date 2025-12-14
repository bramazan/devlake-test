using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Connectors;

public abstract class PaymentConnectorBase : IConnector
{
    public abstract Guid ConnectorConfigId { get; }
    public abstract string ConnectorName { get; }
    public abstract ConnectorType ConnectorType { get; }
    public abstract IReadOnlyList<string> SupportedCurrencies { get; }
    public abstract IReadOnlyList<string> SupportedCardBrands { get; }
    public abstract IReadOnlyList<int> SupportedInstallments { get; }
    public abstract int TimeoutSeconds { get; }
    public abstract int RetryCount { get; }
    public abstract bool IsActive { get; }

    public abstract Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default);
}

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Gateways;

/// <summary>
/// Abstract base class for payment gateways.
/// Gateway = Bank/PSP entegrasyon kodu
/// </summary>
public abstract class PaymentGatewayBase : IGateway
{
    public abstract Guid ConnectorConfigId { get; }
    public abstract string GatewayName { get; }
    public abstract ConnectorType ConnectorType { get; }
    public abstract IReadOnlyList<string> SupportedCurrencies { get; }
    public abstract IReadOnlyList<string> SupportedCardBrands { get; }
    public abstract IReadOnlyList<int> SupportedInstallments { get; }
    public abstract int TimeoutSeconds { get; }
    public abstract int RetryCount { get; }
    public abstract bool IsActive { get; }

    public abstract Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default);
}

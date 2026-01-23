using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Enums;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Base interface for payment gateways.
/// Gateway = Bank/PSP entegrasyon kodu (NestPay, İşbank, Garanti vb.)
/// Connector (entity) = Kurum bilgisi (DB'de saklanır)
/// </summary>
public interface IGateway
{
    /// <summary>
    /// Connector konfigürasyon ID'si (Master DB: connector_configurations.id)
    /// </summary>
    Guid ConnectorConfigId { get; }
    
    /// <summary>
    /// Gateway adı (NestPay, İşbank, vb.)
    /// </summary>
    string GatewayName { get; }
    
    /// <summary>
    /// Connector tipi (Master DB: connectors.type)
    /// </summary>
    ConnectorType ConnectorType { get; }
    
    /// <summary>
    /// Desteklenen para birimleri
    /// </summary>
    IReadOnlyList<string> SupportedCurrencies { get; }
    
    /// <summary>
    /// Desteklenen kart markaları
    /// </summary>
    IReadOnlyList<string> SupportedCardBrands { get; }
    
    /// <summary>
    /// Desteklenen taksit sayıları
    /// </summary>
    IReadOnlyList<int> SupportedInstallments { get; }
    
    /// <summary>
    /// Timeout süresi
    /// </summary>
    int TimeoutSeconds { get; }
    
    /// <summary>
    /// Retry sayısı
    /// </summary>
    int RetryCount { get; }
    
    /// <summary>
    /// Aktif durumu
    /// </summary>
    bool IsActive { get; }
    
    /// <summary>
    /// Sağlık kontrolü
    /// </summary>
    Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default);
}

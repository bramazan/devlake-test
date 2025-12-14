using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Enums;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IConnector
{
    /// <summary>
    /// Connector konfigürasyon ID'si (Master DB: connector_configurations.id)
    /// </summary>
    Guid ConnectorConfigId { get; }
    
    /// <summary>
    /// Connector adı (Master DB: connector_configurations.name)
    /// </summary>
    string ConnectorName { get; }
    
    /// <summary>
    /// Connector tipi (Master DB: connectors.type)
    /// </summary>
    ConnectorType ConnectorType { get; }
    
    /// <summary>
    /// Desteklenen para birimleri (Master DB: connector_configurations.supported_currencies - JSONB'den)
    /// </summary>
    IReadOnlyList<string> SupportedCurrencies { get; }
    
    /// <summary>
    /// Desteklenen kart markaları (Master DB: connector_configurations.supported_card_brands - JSONB'den)
    /// </summary>
    IReadOnlyList<string> SupportedCardBrands { get; }
    
    /// <summary>
    /// Desteklenen taksit sayıları
    /// </summary>
    IReadOnlyList<int> SupportedInstallments { get; }
    
    /// <summary>
    /// Timeout süresi (Master DB: connector_configurations.timeout_seconds)
    /// </summary>
    int TimeoutSeconds { get; }
    
    /// <summary>
    /// Retry sayısı (Master DB: connector_configurations.retry_count)
    /// </summary>
    int RetryCount { get; }
    
    /// <summary>
    /// Aktif durumu (Master DB: connector_configurations.is_active)
    /// </summary>
    bool IsActive { get; }
    
    /// <summary>
    /// Sağlık kontrolü
    /// </summary>
    Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default);
}

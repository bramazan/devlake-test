using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Void gateway interface - İptal işlemleri
/// </summary>
public interface IVoidGateway : IGateway
{
    /// <summary>
    /// İptal işlemi - Gün sonu kapanmadan önce
    /// </summary>
    Task<PaymentRouterData<VoidRequest, VoidResponse>> ProcessVoidAsync(
        PaymentRouterData<VoidRequest, VoidResponse> routerData,
        CancellationToken ct = default);
}

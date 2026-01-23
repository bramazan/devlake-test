using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Refund gateway interface - İade işlemleri
/// </summary>
public interface IRefundGateway : IGateway
{
    /// <summary>
    /// İade işlemi - Gün sonu kapandıktan sonra
    /// </summary>
    Task<PaymentRouterData<RefundRequest, RefundResponse>> ProcessRefundAsync(
        PaymentRouterData<RefundRequest, RefundResponse> routerData,
        CancellationToken ct = default);
}

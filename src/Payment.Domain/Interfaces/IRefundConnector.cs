using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IRefundConnector : IConnector
{
    /// <summary>
    /// İade işlemi - api_logs tablosuna kaydedilir
    /// </summary>
    Task<PaymentRouterData<RefundRequest, RefundResponse>> ProcessRefundAsync(
        PaymentRouterData<RefundRequest, RefundResponse> routerData,
        CancellationToken ct = default);
}

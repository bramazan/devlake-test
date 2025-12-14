using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IVoidConnector : IConnector
{
    /// <summary>
    /// İptal işlemi - api_logs tablosuna kaydedilir
    /// </summary>
    Task<PaymentRouterData<VoidRequest, VoidResponse>> ProcessVoidAsync(
        PaymentRouterData<VoidRequest, VoidResponse> routerData,
        CancellationToken ct = default);
}

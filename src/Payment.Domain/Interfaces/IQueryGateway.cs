using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Query gateway interface - Sorgulama işlemleri
/// Banka-agnostik işlem sorgulama (NestPay: OrderInquiry)
/// </summary>
public interface IQueryGateway : IGateway
{
    /// <summary>
    /// İşlem sorgulama - Bankadan işlem durumunu sorgular
    /// </summary>
    Task<PaymentRouterData<QueryRequest, QueryResponse>> QueryPaymentAsync(
        PaymentRouterData<QueryRequest, QueryResponse> routerData,
        CancellationToken ct = default);
}

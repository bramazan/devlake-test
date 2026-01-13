using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Unified interface for payment connectors.
/// Includes Non-3D payment, 3D Secure, and query functionality.
/// All Turkish banks support both Non-3D and 3D Secure payments.
/// </summary>
public interface IPaymentConnector : IConnector
{
    #region Non-3D Payment

    /// <summary>
    /// Non-3D ödeme işlemi
    /// </summary>
    Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// İşlem sorgulama - OrderInquiry
    /// </summary>
    Task<PaymentRouterData<QueryRequest, QueryResponse>> QueryPaymentAsync(
        PaymentRouterData<QueryRequest, QueryResponse> routerData,
        CancellationToken ct = default);


    #endregion

    #region 3D Secure

    /// <summary>
    /// 3D Secure başlatma - Banka 3D sayfasına yönlendirme için gerekli verileri hazırlar
    /// </summary>
    Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// 3D Secure tamamlama - Banka callback'inden sonra ödemeyi tamamlar
    /// </summary>
    Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// 3D Secure callback doğrulama - Bankadan gelen callback'i doğrular
    /// </summary>
    Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default);

    #endregion
}

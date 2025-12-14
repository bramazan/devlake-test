using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;

namespace Payment.Domain.Interfaces;

public interface IPaymentConnector : IConnector
{
    /// <summary>
    /// Non-3D ödeme işlemi
    /// </summary>
    Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// İşlem sorgulama
    /// </summary>
    Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default);
    
    // ==================== 3D Secure Metodları ====================
    
    /// <summary>
    /// 3D Secure başlatma - Banka 3D sayfasına yönlendirme için gerekli verileri hazırlar
    /// api_logs tablosuna request/response kaydedilir
    /// </summary>
    /// <param name="routerData">Ödeme isteği verileri</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>3D Secure başlatma yanıtı (HTML form veya redirect URL)</returns>
    Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// 3D Secure tamamlama - Banka callback'inden sonra ödemeyi tamamlar
    /// api_logs tablosuna request/response kaydedilir
    /// </summary>
    /// <param name="routerData">3D callback verileri</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Ödeme sonucu</returns>
    Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default);
    
    /// <summary>
    /// 3D Secure callback doğrulama - Bankadan gelen callback'i doğrular
    /// Hash/signature kontrolü yapar
    /// </summary>
    /// <param name="callbackData">Bankadan gelen callback verileri</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Doğrulama sonucu</returns>
    Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default);
}

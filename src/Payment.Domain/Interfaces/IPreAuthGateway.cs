using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Pre-authorization gateway interface.
/// PreAuth = Kart limitini bloke et, para çekme
/// Capture = Bloke edilen tutarı çek
/// </summary>
public interface IPreAuthGateway : IGateway
{
    /// <summary>
    /// PreAuth işlemi - Kart limitini bloke eder, para çekmez
    /// </summary>
    Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPreAuthAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default);

    /// <summary>
    /// Capture işlemi - Pre-authorized amount'ı çeker (full/partial)
    /// </summary>
    Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default);
}

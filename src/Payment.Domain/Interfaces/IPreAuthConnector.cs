using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IPreAuthConnector : IConnector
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


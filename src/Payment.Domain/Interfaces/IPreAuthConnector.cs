using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IPreAuthConnector : IConnector
{
    /// <summary>
    /// Capture işlemi - Pre-authorized amount'ı çeker (full/partial)
    /// </summary>
    Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default);
}


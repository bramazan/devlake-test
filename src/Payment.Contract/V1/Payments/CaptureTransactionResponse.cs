using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class CaptureTransactionResponse
{
    public string CaptureId { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public Money Amount { get; set; } = null!;
    public string Status { get; set; } = string.Empty;  // COMPLETED, PARTIALLY_CAPTURED
    public decimal TotalCaptured { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime? CapturedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}

namespace Payment.Contract.V1.Installments;

public record InstallmentRequest(string BinNumber, decimal Price, string Currency = "TRY");
namespace Payment.Application.Interfaces;

public interface IUserDataExportService
{
    Task<byte[]> ExportMerchantDataAsync(Guid merchantId, CancellationToken cancellationToken = default);
}

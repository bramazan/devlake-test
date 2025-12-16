using Payment.Domain.Enums;

namespace Payment.Domain.Services;

public interface IMerchantParameterService
{
    MerchantType GetMerchantType(string taxId);
    string GenerateSubMerchantKey(string taxId);
    bool ValidateMcc(string mcc);
}

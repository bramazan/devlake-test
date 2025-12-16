using Payment.Domain.Enums;

namespace Payment.Domain.Services;

public class MerchantParameterService : IMerchantParameterService
{
    public MerchantType GetMerchantType(string taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId))
            throw new ArgumentNullException(nameof(taxId));

        return taxId.Length == 11 ? MerchantType.Private : MerchantType.Corporate;
    }

    public string GenerateSubMerchantKey(string taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId))
            throw new ArgumentNullException(nameof(taxId));
            
        return $"M_{taxId}";
    }

    public bool ValidateMcc(string mcc)
    {
        if (string.IsNullOrWhiteSpace(mcc))
            return false;
            
        return mcc.Length == 4 && mcc.All(char.IsDigit);
    }
}

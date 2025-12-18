using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class TransactionSplit : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public decimal PlatformAmount { get; private set; }
    public decimal SubMerchantAmount { get; private set; }
    public decimal RemainingAmount { get; private set; }
    
    // Navigation property could be added if Transaction entity is in the same context/assembly
    // public virtual Transaction Transaction { get; private set; }

    #pragma warning disable CS8618
    private TransactionSplit() { }
    #pragma warning restore CS8618

    public TransactionSplit(Guid transactionId, decimal platformAmount, decimal subMerchantAmount, decimal remainingAmount)
    {
        TransactionId = transactionId;
        PlatformAmount = platformAmount;
        SubMerchantAmount = subMerchantAmount;
        RemainingAmount = remainingAmount;
        CreatedAt = DateTime.UtcNow;
    }
}

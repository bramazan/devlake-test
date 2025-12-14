using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class Buyer : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public Transaction Transaction { get; private set; } = null!;
    
    public string Name { get; private set; } = string.Empty;
    public string Surname { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? IdentityNumber { get; private set; }
    public string? Locale { get; private set; }
    
    // Soft delete
    public bool IsActive { get; private set; } = true;
    
    private Buyer() { } // EF Core için
    
    public Buyer(
        Guid transactionId,
        string name,
        string surname,
        string email,
        string? phone = null,
        string? identityNumber = null,
        string? locale = null)
    {
        TransactionId = transactionId;
        Name = name;
        Surname = surname;
        Email = email;
        Phone = phone;
        IdentityNumber = identityNumber;
        Locale = locale;
        IsActive = true;
    }
    
    public void Deactivate()
    {
        IsActive = false;
    }
    
    public void Activate()
    {
        IsActive = true;
    }
}

using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Transaction : BaseEntity, IAggregateRoot
{
    // Foreign Keys
    public Guid MerchantId { get; internal set; }
    public Guid ConnectorConfigId { get; internal set; }
    public Guid? BuyerId { get; internal set; }
    public Guid? CardId { get; internal set; }
    
    // Business Fields
    public string? BasketId { get; internal set; }
    public string? ExternalId { get; internal set; }
    public string? Description { get; internal set; }  // Transaction description (shown on bank statement)
    public decimal Amount { get; internal set; }          // DECIMAL(19,4)
    public string Currency { get; internal set; } = "TRY";
    
    // Payment classification
    public PaymentType PaymentType { get; internal set; }
    public short InstallmentCount { get; internal set; } = 1;  // 1 = single payment (peşin)
    public bool Is3DSecure { get; internal set; } = false;
    public bool IsActive { get; internal set; } = true;
    
    // Transaction state
    public TransactionStatus Status { get; internal set; }
    public OperationType OperationType { get; internal set; }
    
    // Denormalized for reporting (populated on insert, avoids JOINs)
    public string? BankCode { get; internal set; }  // HALKBANK, GARANTI, AKBANK, etc.
    public string MaskedCardNumber { get; internal set; } = string.Empty;
    public CardBrand CardBrand { get; internal set; }  // Changed to enum per DBML
    public string CardHolderName { get; internal set; } = string.Empty;
    
    // Computed properties (not persisted to DB, calculated from child entities)
    public decimal TotalCapturedAmount => Captures?.Where(c => c.Status == SubOperationStatus.Success).Sum(c => c.Amount) ?? 0;
    
    // Refund tracking
    public decimal? RefundedAmount { get; internal set; }
    
    // Completion timestamp
    public DateTime? CompletedAt { get; private set; }

    
    /// <summary>
    /// Row version for optimistic concurrency control (PostgreSQL xmin).
    /// </summary>
    public uint RowVersion { get; internal set; }
    
    // Navigation Properties
    public Merchant Merchant { get; internal set; } = null!;
    public ConnectorConfiguration ConnectorConfig { get; internal set; } = null!;
    public Buyer? Buyer { get; internal set; }
    public Card? Card { get; internal set; }
    public TransactionDetails? Details { get; internal set; }  // 1:1 for extended data
    public ICollection<BasketItem> BasketItems { get; internal set; } = new List<BasketItem>();
    public ICollection<Capture> Captures { get; internal set; } = new List<Capture>();
    
    internal Transaction() { } // For EF Core and Testing
    
    public Transaction(
        Guid merchantId,
        Guid connectorConfigId,
        decimal amount,
        string currency,
        OperationType operationType,
        PaymentType paymentType,
        short installmentCount = 1,
        bool is3DSecure = false,
        string? externalId = null,
        string? description = null,
        string? bankCode = null,
        Guid? cardId = null,
        string maskedCardNumber = "",
        CardBrand cardBrand = default,
        string cardHolderName = "",
        string? basketId = null)
    {
        MerchantId = merchantId;
        ConnectorConfigId = connectorConfigId;
        Amount = amount;
        Currency = currency;
        OperationType = operationType;
        PaymentType = paymentType;
        InstallmentCount = installmentCount;
        Is3DSecure = is3DSecure;
        ExternalId = externalId;
        Description = description;
        BankCode = bankCode;
        CardId = cardId;
        MaskedCardNumber = maskedCardNumber;
        CardBrand = cardBrand;
        CardHolderName = cardHolderName;
        BasketId = basketId;
        Status = TransactionStatus.Created;
    }
    
    // Domain Methods
    public void SetBuyer(Buyer buyer)
    {
        Buyer = buyer;
        BuyerId = buyer.Id;
    }
    
    public void AddBasketItem(BasketItem item)
    {
        BasketItems.Add(item);
    }
    
    public void MarkAsProcessing()
    {
        Status = TransactionStatus.Processing;
    }
    
    public void MarkAsAuthorized()
    {
        Status = TransactionStatus.Authorized;
    }
    
    public void MarkAsCompleted()
    {
        Status = TransactionStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        AddDomainEvent(new Events.PaymentCompletedEvent(Id, MerchantId, Amount, Currency));
    }
    
    public void MarkAsFailed(string errorCode, string errorMessage)
    {
        Status = TransactionStatus.Failed;

        // Store error details in TransactionDetails
        EnsureDetailsExists();
        Details!.SetError(errorCode, errorMessage);

        AddDomainEvent(new Events.PaymentFailedEvent(Id, MerchantId, errorCode, errorMessage));
    }
    
    /// <summary>
    /// Marks transaction as canceled/voided. Can only cancel Authorized or Completed transactions within 24 hours.
    /// Note: Void details (reason, timestamp) should be tracked in TransactionDetails.
    /// </summary>
    public void MarkAsCanceled(string? reason = null)
    {
        if (Status != TransactionStatus.Authorized && Status != TransactionStatus.Completed && Status != TransactionStatus.Processing)
            throw new InvalidOperationException($"Cannot cancel transaction in status {Status}. Only Authorized, Processing, or Completed transactions can be canceled.");
        
        var timeSinceCreation = DateTime.UtcNow - CreatedAt;
        if (timeSinceCreation.TotalHours > 24)
            throw new InvalidOperationException("Cannot cancel transaction after EOD (24 hours). Use refund instead.");
        
        Status = TransactionStatus.Canceled;
        
        AddDomainEvent(new Events.PaymentVoidedEvent(Id, MerchantId, Amount, Currency, reason));
    }
    
    /// <summary>
    /// Marks transaction as fully refunded. Can only refund Completed transactions.
    /// </summary>
    public void MarkAsRefunded(string? reason = null)
    {
        if (Status != TransactionStatus.Completed)
            throw new InvalidOperationException($"Cannot refund transaction in status {Status}. Only Completed transactions can be refunded.");
        
        Status = TransactionStatus.Refunded;
        RefundedAmount = Amount;
        
        AddDomainEvent(new Events.PaymentRefundedEvent(Id, MerchantId, Amount, Currency, reason));
    }
    
    /// <summary>
    /// Marks transaction as partially refunded. Accumulates refunded amount.
    /// </summary>
    public void MarkAsPartiallyRefunded(decimal refundAmount, string? reason = null)
    {
        if (Status != TransactionStatus.Completed)
            throw new InvalidOperationException($"Cannot refund transaction in status {Status}. Only Completed transactions can be refunded.");
        
        var newTotalRefunded = (RefundedAmount ?? 0) + refundAmount;
        if (newTotalRefunded > Amount)
            throw new InvalidOperationException($"Total refund amount ({newTotalRefunded}) cannot exceed original amount ({Amount}).");
        
        RefundedAmount = newTotalRefunded;
        // Status remains Completed for partial refunds (PartiallyRefunded is calculated at runtime)
        
        AddDomainEvent(new Events.PaymentRefundedEvent(Id, MerchantId, refundAmount, Currency, reason));
    }
    

    /// <summary>
    /// Initiates 3D Secure flow. Status set to Processing.
    /// 3D Secure details are now tracked entirely in TransactionDetails entity.
    /// </summary>
    public void InitThreeDS(string sessionId)
    {
        if (Status != TransactionStatus.Created && Status != TransactionStatus.Processing)
            throw new InvalidOperationException($"Cannot init 3DS from status {Status}");
        
        Is3DSecure = true;
        Status = TransactionStatus.Processing;

        EnsureDetailsExists();
        Details!.InitThreeDS(SecureType.ThreedsV2);
    }
    
    // Capture Domain Methods (Pre-Auth)
    
    /// <summary>
    /// Adds a capture to the transaction. Validates status, amount, and currency.
    /// </summary>
    /// <param name="amount">Amount to capture</param>
    /// <param name="currency">Currency (must match transaction currency)</param>
    /// <param name="reason">Reason for capture (optional)</param>
    /// <returns>Created Capture entity</returns>
    public Capture AddCapture(decimal amount, string currency, string? reason)
    {
        if (Status != TransactionStatus.Authorized)
        {
            throw new InvalidOperationException(
                $"Cannot capture transaction in status {Status}");
        }

        // Validation: Check remaining amount
        var remainingAmount = Amount - TotalCapturedAmount;
        if (amount > remainingAmount)
        {
            throw new InvalidOperationException(
                $"Capture amount {amount} exceeds remaining authorized amount {remainingAmount}");
        }

        // Validation: Currency matching
        if (currency != Currency)
        {
            throw new InvalidOperationException(
                $"Capture currency {currency} must match transaction currency {Currency}");
        }

        // Create new capture entity
        var capture = new Capture(Id, amount);
        Captures.Add(capture);

        return capture;
    }

    /// <summary>
    /// Marks a capture as completed and updates transaction status and total captured amount.
    /// </summary>
    /// <param name="captureId">ID of the capture to complete</param>
    /// <param name="capturedAmount">Amount successfully captured</param>
    /// <param name="providerCaptureId">Provider's capture reference ID</param>
    public void MarkCaptureCompleted(
        Guid captureId, 
        decimal capturedAmount, 
        string? providerCaptureId)
    {
        var capture = Captures.FirstOrDefault(c => c.Id == captureId);
        if (capture == null)
        {
            throw new InvalidOperationException(
                $"Capture {captureId} not found");
        }

        // Update capture status
        capture.MarkAsCompleted(providerCaptureId);

        // Total captured amount is now calculated by computed property
        // Update transaction status (partial capture is determined by comparing TotalCapturedAmount vs Amount)
        if (TotalCapturedAmount >= Amount)
        {
            Status = TransactionStatus.Completed;
        }
        // For partial capture, status remains Authorized until full capture

        // Raise domain event
        AddDomainEvent(new Events.PaymentCapturedEvent(
            TransactionId: Id,
            CaptureId: captureId,
            MerchantId: MerchantId,
            Amount: capturedAmount,
            Currency: Currency,
            IsFullCapture: TotalCapturedAmount >= Amount,
            Reason: null, // Capture no longer stores reason
            OccurredOn: DateTime.UtcNow));
    }

    /// <summary>
    /// Marks a capture as failed with error details.
    /// </summary>
    /// <param name="captureId">ID of the capture that failed</param>
    /// <param name="errorCode">Error code from provider</param>
    /// <param name="errorMessage">Error message from provider</param>
    public void MarkCaptureFailed(Guid captureId, string errorCode, string errorMessage)
    {
        var capture = Captures.FirstOrDefault(c => c.Id == captureId);
        if (capture == null)
        {
            throw new InvalidOperationException(
                $"Capture {captureId} not found");
        }

        capture.MarkAsFailed();
        
        // Transaction status remains Authorized or PartiallyCaptured
        // (we don't change status on failed capture)
    }

    /// <summary>
    /// Sets the provider transaction ID. Creates TransactionDetails if needed.
    /// </summary>
    public void SetProviderTransactionId(string providerTransactionId)
    {
        if (string.IsNullOrWhiteSpace(providerTransactionId))
        {
            throw new ArgumentException(
                "Provider transaction ID cannot be null or empty",
                nameof(providerTransactionId));
        }

        EnsureDetailsExists();
        Details!.SetProviderReferences(providerTransactionId, null, null);
    }

    /// <summary>
    /// Sets 3D Secure verification data. Creates TransactionDetails if needed.
    /// </summary>
    public void Set3DSecureData(string? cavv, string? eci, string? xid, string? mdStatus, string? md)
    {
        EnsureDetailsExists();
        Details!.SetThreeDSecureData(cavv, eci, xid, mdStatus, md);
    }

    private void EnsureDetailsExists()
    {
        if (Details == null)
        {
            Details = TransactionDetails.Create(Id);
        }
    }
}


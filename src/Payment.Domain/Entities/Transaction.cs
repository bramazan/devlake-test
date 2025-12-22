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
    public string OrderId { get; private set; } = string.Empty;
    public string? ExternalId { get; internal set; }
    public string? Description { get; internal set; }  // Transaction description (shown on bank statement)
    public decimal Amount { get; internal set; }          // DECIMAL(19,4)
    public string Currency { get; internal set; } = "TRY";
    
    // Payment classification
    public PaymentType PaymentType { get; internal set; }
    public int InstallmentCount { get; internal set; } = 1;  // 1 = single payment (peşin)
    public bool Is3DSecure { get; internal set; } = false;
    
    // Transaction state
    public TransactionStatus Status { get; internal set; }
    public OperationType OperationType { get; internal set; }
    
    // Denormalized for reporting (populated on insert, avoids JOINs)
    public string? BankCode { get; internal set; }  // HALKBANK, GARANTI, AKBANK, etc.
    public string MaskedCardNumber { get; internal set; } = string.Empty;
    public string CardBrand { get; internal set; } = string.Empty;
    public string CardHolderName { get; internal set; } = string.Empty;
    
    // Error Info
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    // 3D Secure Fields
    public string? ThreeDSessionId { get; private set; }
    public DateTime? ThreeDInitiatedAt { get; private set; }
    public DateTime? ThreeDCompletedAt { get; private set; }
    
    // 3D Secure Callback Data
    public string? Cavv { get; private set; }
    public string? Eci { get; private set; }
    public string? Xid { get; private set; }
    public string? MdStatus { get; private set; }
    
    // Void/Cancel Fields
    public DateTime? VoidedAt { get; private set; }
    public string? VoidReason { get; private set; }
    
    // Refund Fields (calculated at runtime: IsPartiallyRefunded = TotalRefundedAmount > 0 && TotalRefundedAmount < Amount)
    public decimal TotalRefundedAmount { get; private set; } = 0;  // DECIMAL(19,4)
    
    // Capture Fields (Pre-Auth)
    public decimal TotalCapturedAmount { get; private set; } = 0;  // DECIMAL(19,4)
    public DateTime? AuthorizedAt { get; private set; }
    public DateTime? PreAuthExpiresAt { get; private set; }
    
    // Completion timestamp
    public DateTime? CompletedAt { get; private set; }
    
    // DCC (Dynamic Currency Conversion) Fields
    public bool DccAccepted { get; private set; } = false;
    public string? CardholderCurrency { get; private set; }
    public decimal? CardholderAmount { get; private set; }
    public decimal? DccExchangeRate { get; private set; }
    public decimal? DccSpreadRate { get; private set; }
    public decimal? DccMarkupAmount { get; private set; }
    
    // Ledger Fields
    public string? LedgerTransactionId { get; private set; }
    
    // Audit Fields (NO deleted_at for transactions - regulatory compliance)
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    
    // Navigation Properties
    public Merchant Merchant { get; internal set; } = null!;
    public ConnectorConfiguration ConnectorConfig { get; internal set; } = null!;
    public Buyer? Buyer { get; internal set; }
    public TransactionDetails? Details { get; internal set; }  // 1:1 for extended data
    public ICollection<BasketItem> BasketItems { get; internal set; } = new List<BasketItem>();
    public ICollection<Refund> Refunds { get; internal set; } = new List<Refund>();
    public ICollection<Capture> Captures { get; internal set; } = new List<Capture>();
    
    internal Transaction() { } // For EF Core and Testing
    
    public Transaction(
        Guid merchantId,
        Guid connectorConfigId,
        string orderId,
        decimal amount,
        string currency,
        OperationType operationType,
        PaymentType paymentType,
        int installmentCount = 1,
        bool is3DSecure = false,
        string? externalId = null,
        string? description = null,
        string? bankCode = null,
        Guid? cardId = null,
        string maskedCardNumber = "",
        string cardBrand = "",
        string cardHolderName = "",
        Guid? createdBy = null)
    {
        MerchantId = merchantId;
        ConnectorConfigId = connectorConfigId;
        OrderId = orderId;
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
        Status = TransactionStatus.Created;
        CreatedBy = createdBy;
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
    
    public void MarkAsProcessing(Guid? updatedBy = null)
    {
        Status = TransactionStatus.Processing;
        UpdatedBy = updatedBy;
    }
    
    public void MarkAsAuthorized(Guid? updatedBy = null)
    {
        Status = TransactionStatus.Authorized;
        UpdatedBy = updatedBy;
    }
    
    public void MarkAsCompleted(Guid? updatedBy = null)
    {
        Status = TransactionStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;

        AddDomainEvent(new Events.PaymentCompletedEvent(Id, MerchantId, Amount, Currency));
    }
    
    public void MarkAsFailed(string errorCode, string errorMessage, Guid? updatedBy = null)
    {
        Status = TransactionStatus.Failed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        UpdatedBy = updatedBy;

        AddDomainEvent(new Events.PaymentFailedEvent(Id, MerchantId, errorCode, errorMessage));
    }
    
    public void MarkAsCanceled(Guid? updatedBy = null)
    {
        Status = TransactionStatus.Canceled;
        UpdatedBy = updatedBy;
    }
    
    // 3D Secure Domain Methods (NOTE: 3D Secure state is now tracked via is_3d_secure and TransactionDetails)
    
    /// <summary>
    /// Initiates 3D Secure flow. Status remains Processing.
    /// 3D Secure state is tracked in TransactionDetails entity.
    /// </summary>
    public void InitThreeDS(string sessionId, Guid? updatedBy = null)
    {
        if (Status != TransactionStatus.Created && Status != TransactionStatus.Processing)
            throw new InvalidOperationException($"Cannot init 3DS from status {Status}");
        
        ThreeDSessionId = sessionId;
        ThreeDInitiatedAt = DateTime.UtcNow;
        Status = TransactionStatus.Processing;
        UpdatedBy = updatedBy;
    }
    
    /// <summary>
    /// Sets 3D Secure callback data from bank response
    /// </summary>
    public void SetThreeDSecureData(string? cavv, string? eci, string? xid, string? mdStatus)
    {
        Cavv = cavv;
        Eci = eci;
        Xid = xid;
        MdStatus = mdStatus;
        ThreeDCompletedAt = DateTime.UtcNow;
    }
    
    // Void/Cancel Domain Methods
    
    /// <summary>
    /// Marks transaction as canceled/voided. Can only cancel Authorized or Completed transactions within 24 hours of creation.
    /// Note: Voided status was merged into Canceled as per DB design v2.
    /// </summary>
    /// <param name="reason">Reason for canceling the transaction</param>
    /// <param name="updatedBy">User who initiated the cancel operation</param>
    public void MarkAsVoided(string? reason, Guid? updatedBy = null)
    {
        if (Status != TransactionStatus.Authorized && Status != TransactionStatus.Completed)
            throw new InvalidOperationException($"Cannot cancel transaction in status {Status}. Only Authorized or Completed transactions can be canceled.");
        
        var timeSinceCreation = DateTime.UtcNow - CreatedAt;
        if (timeSinceCreation.TotalHours > 24)
            throw new InvalidOperationException("Cannot cancel transaction after EOD (24 hours). Use refund instead.");
        
        Status = TransactionStatus.Canceled;
        VoidedAt = DateTime.UtcNow;
        VoidReason = reason;
        UpdatedBy = updatedBy;
        
        AddDomainEvent(new Events.PaymentVoidedEvent(Id, MerchantId, Amount, Currency, reason));
    }
    
    // Refund Domain Methods
    
    /// <summary>
    /// Adds a refund to the transaction. Validates status, amount, and currency.
    /// </summary>
    /// <param name="amount">Amount to refund</param>
    /// <param name="currency">Currency (must match transaction currency)</param>
    /// <param name="reason">Reason for refund</param>
    /// <returns>Created Refund entity</returns>
    public Refund AddRefund(decimal amount, string currency, string? reason)
    {
        // Allow refund from Completed or Refunded (for partial refunds)
        if (Status != TransactionStatus.Completed && Status != TransactionStatus.Refunded)
            throw new InvalidOperationException($"Cannot refund transaction in status {Status}");
        
        var remainingAmount = Amount - TotalRefundedAmount;
        if (amount > remainingAmount)
            throw new InvalidOperationException(
                $"Refund amount {amount} exceeds remaining amount {remainingAmount}");
        
        if (currency != Currency)
            throw new InvalidOperationException(
                $"Refund currency {currency} must match transaction currency {Currency}");
        
        var refund = new Refund(Id, amount, currency, reason);
        Refunds.Add(refund);
        
        return refund;
    }
    
    /// <summary>
    /// Marks a refund as completed and updates transaction status and total refunded amount.
    /// </summary>
    /// <param name="refundId">ID of the refund to complete</param>
    /// <param name="refundedAmount">Amount successfully refunded</param>
    /// <param name="providerRefundId">Provider's refund reference ID</param>
    public void MarkRefundCompleted(Guid refundId, decimal refundedAmount, string? providerRefundId)
    {
        var refund = Refunds.FirstOrDefault(r => r.Id == refundId);
        if (refund == null)
            throw new InvalidOperationException($"Refund {refundId} not found");
        
        refund.MarkAsCompleted(providerRefundId);
        TotalRefundedAmount += refundedAmount;
        
        // Always set to Refunded - partial refund is determined by comparing TotalRefundedAmount vs Amount
        Status = TransactionStatus.Refunded;
        
        AddDomainEvent(new Events.PaymentRefundedEvent(
            TransactionId: Id,
            RefundId: refundId,
            MerchantId: MerchantId,
            Amount: refundedAmount,
            Currency: Currency,
            IsFullRefund: TotalRefundedAmount >= Amount,
            Reason: refund.Reason,
            OccurredOn: DateTime.UtcNow));
    }
    
    /// <summary>
    /// Marks a refund as failed with error details.
    /// </summary>
    /// <param name="refundId">ID of the refund that failed</param>
    /// <param name="errorCode">Error code from provider</param>
    /// <param name="errorMessage">Error message from provider</param>
    public void MarkRefundFailed(Guid refundId, string errorCode, string errorMessage)
    {
        var refund = Refunds.FirstOrDefault(r => r.Id == refundId);
        if (refund == null)
            throw new InvalidOperationException($"Refund {refundId} not found");
        
        refund.MarkAsFailed(errorCode, errorMessage);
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
        // Validation: Can only capture authorized transactions (partial capture is determined at runtime)
        if (Status != TransactionStatus.Authorized)
        {
            throw new InvalidOperationException(
                $"Cannot capture transaction in status {Status}");
        }

        // Validation: Check pre-auth expiration
        if (PreAuthExpiresAt.HasValue && DateTime.UtcNow > PreAuthExpiresAt.Value)
        {
            throw new InvalidOperationException(
                "Pre-authorization has expired");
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
        var capture = new Capture(Id, amount, currency, reason);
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

        // Update transaction amounts
        TotalCapturedAmount += capturedAmount;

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
            Reason: capture.Reason,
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

        capture.MarkAsFailed(errorCode, errorMessage);
        
        // Transaction status remains Authorized or PartiallyCaptured
        // (we don't change status on failed capture)
    }

    /// <summary>
    /// Sets pre-auth expiration for authorized transactions.
    /// </summary>
    /// <param name="expirationDays">Number of days until pre-auth expires</param>
    public void SetPreAuthExpiration(int expirationDays)
    {
        if (OperationType != OperationType.PreAuth)
        {
            throw new InvalidOperationException(
                "Can only set expiration for pre-auth transactions");
        }

        AuthorizedAt = DateTime.UtcNow;
        PreAuthExpiresAt = DateTime.UtcNow.AddDays(expirationDays);
    }

    /// <summary>
    /// Sets DCC (Dynamic Currency Conversion) data when cardholder accepts the offer.
    /// </summary>
    /// <param name="offer">The DCC offer that was accepted</param>
    public void SetDccData(ValueObjects.DccOffer offer)
    {
        if (offer == null)
            throw new ArgumentNullException(nameof(offer));
        
        if (offer.MerchantCurrency != Currency)
            throw new InvalidOperationException(
                "DCC offer merchant currency must match transaction currency");
        
        DccAccepted = true;
        CardholderCurrency = offer.CardholderCurrency;
        CardholderAmount = offer.CardholderAmount;
        DccExchangeRate = offer.ExchangeRate;
        DccSpreadRate = offer.SpreadRate;
        DccMarkupAmount = offer.MarkupAmount;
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
    
    private void EnsureDetailsExists()
    {
        if (Details == null)
        {
            Details = TransactionDetails.Create(Id);
        }
    }

    /// <summary>
    /// Sets the reference ID from the ledger system (Formance).
    /// </summary>
    public void SetLedgerTransactionId(string ledgerTransactionId)
    {
        LedgerTransactionId = ledgerTransactionId;
    }
}


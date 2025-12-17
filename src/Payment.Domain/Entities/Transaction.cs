using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Transaction : BaseEntity, IAggregateRoot
{
    // Foreign Keys
    public Guid MerchantId { get; private set; }
    public Guid? SubMerchantId { get; private set; }
    public Guid ConnectorConfigId { get; private set; }
    public Guid? CardId { get; private set; }
    public Guid? BuyerId { get; private set; }
    public Guid? BillingAddressId { get; private set; }  // FK → addresses table
    public Guid? ShippingAddressId { get; private set; } // FK → addresses table
    
    // Business Fields
    public string OrderId { get; private set; } = string.Empty;
    public string? ExternalId { get; private set; }
    public decimal Amount { get; private set; }          // DECIMAL(19,4)
    public decimal PaidAmount { get; private set; }      // DECIMAL(19,4)
    public string Currency { get; private set; } = "TRY";
    public int InstallmentCount { get; private set; } = 1;
    public decimal CommissionRate { get; private set; }  // DECIMAL(8,4)
    public decimal CommissionAmount { get; private set; } // DECIMAL(19,4)
    
    // Status & Type
    public TransactionStatus Status { get; private set; }
    public OperationType OperationType { get; private set; }
    public PaymentType PaymentType { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    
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
    
    // Refund Fields
    public decimal TotalRefundedAmount { get; private set; } = 0;  // DECIMAL(19,4)
    
    // Audit Fields (NO deleted_at for transactions - regulatory compliance)
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    
    // Navigation Properties
    public Merchant Merchant { get; private set; } = null!;
    // public SubMerchant? SubMerchant { get; private set; }
    public ConnectorConfiguration ConnectorConfig { get; private set; } = null!;
    // public Card? Card { get; private set; }
    public Buyer? Buyer { get; private set; }
    public Address? BillingAddress { get; private set; }  // Changed from BillingAddress type
    public Address? ShippingAddress { get; private set; } // Changed from ShippingAddress type
    public ICollection<BasketItem> BasketItems { get; private set; } = new List<BasketItem>();
    public ICollection<Refund> Refunds { get; private set; } = new List<Refund>();
    // public ICollection<TransactionProviderResponse> ProviderResponses { get; private set; } = new List<TransactionProviderResponse>();
    // public TransactionMetadata? Metadata { get; private set; }
    
    private Transaction() { } // EF Core için
    
    public Transaction(
        Guid merchantId,
        Guid connectorConfigId,
        string orderId,
        decimal amount,
        string currency,
        OperationType operationType,
        PaymentType paymentType,
        PaymentMethod paymentMethod,
        int installmentCount = 1,
        string? externalId = null,
        Guid? subMerchantId = null,
        Guid? cardId = null,
        Guid? createdBy = null)
    {
        MerchantId = merchantId;
        ConnectorConfigId = connectorConfigId;
        OrderId = orderId;
        Amount = amount;
        Currency = currency;
        OperationType = operationType;
        PaymentType = paymentType;
        PaymentMethod = paymentMethod;
        InstallmentCount = installmentCount;
        ExternalId = externalId;
        SubMerchantId = subMerchantId;
        CardId = cardId;
        Status = TransactionStatus.Created;
        PaidAmount = 0;
        CreatedBy = createdBy;
    }
    
    // Domain Methods
    public void SetBuyer(Buyer buyer)
    {
        Buyer = buyer;
        BuyerId = buyer.Id;
    }
    
    /// <summary>
    /// Sets the billing address. Address must have AddressType.Billing.
    /// </summary>
    public void SetBillingAddress(Address address)
    {
        if (address.AddressType != AddressType.Billing)
            throw new InvalidOperationException("Address must be of type Billing");
        
        BillingAddress = address;
        BillingAddressId = address.Id;
    }
    
    /// <summary>
    /// Sets the shipping address. Address must have AddressType.Shipping.
    /// </summary>
    public void SetShippingAddress(Address address)
    {
        if (address.AddressType != AddressType.Shipping)
            throw new InvalidOperationException("Address must be of type Shipping");
        
        ShippingAddress = address;
        ShippingAddressId = address.Id;
    }
    
    public void AddBasketItem(BasketItem item)
    {
        BasketItems.Add(item);
    }
    
    public void SetCommission(decimal rate, decimal amount)
    {
        CommissionRate = rate;
        CommissionAmount = amount;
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
    
    public void MarkAsCompleted(decimal paidAmount, Guid? updatedBy = null)
    {
        Status = TransactionStatus.Completed;
        PaidAmount = paidAmount;
        UpdatedBy = updatedBy;

        AddDomainEvent(new Events.PaymentCompletedEvent(Id, MerchantId, PaidAmount, Currency));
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
    
    // 3D Secure Domain Methods
    
    /// <summary>
    /// Initiates 3D Secure flow with the given session ID
    /// </summary>
    public void InitThreeDS(string sessionId, Guid? updatedBy = null)
    {
        if (Status != TransactionStatus.Created && Status != TransactionStatus.Processing)
            throw new InvalidOperationException($"Cannot init 3DS from status {Status}");
        
        ThreeDSessionId = sessionId;
        ThreeDInitiatedAt = DateTime.UtcNow;
        Status = TransactionStatus.ThreeDInitiated;
        UpdatedBy = updatedBy;
    }
    
    /// <summary>
    /// Marks transaction as pending 3DS callback
    /// </summary>
    public void MarkAsThreeDPending(Guid? updatedBy = null)
    {
        Status = TransactionStatus.ThreeDPending;
        UpdatedBy = updatedBy;
    }
    
    /// <summary>
    /// Marks 3D Secure verification as completed successfully
    /// </summary>
    public void MarkAsThreeDCompleted(Guid? updatedBy = null)
    {
        ThreeDCompletedAt = DateTime.UtcNow;
        Status = TransactionStatus.ThreeDCompleted;
        UpdatedBy = updatedBy;
    }
    
    /// <summary>
    /// Marks 3D Secure verification as failed
    /// </summary>
    public void MarkAsThreeDFailed(string errorCode, string errorMessage, Guid? updatedBy = null)
    {
        Status = TransactionStatus.ThreeDFailed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        UpdatedBy = updatedBy;
        
        AddDomainEvent(new Events.PaymentFailedEvent(Id, MerchantId, errorCode, errorMessage));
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
    }
    
    // Void/Cancel Domain Methods
    
    /// <summary>
    /// Marks transaction as voided/cancelled. Can only void Authorized or Completed transactions within 24 hours of creation.
    /// </summary>
    /// <param name="reason">Reason for voiding the transaction</param>
    /// <param name="updatedBy">User who initiated the void operation</param>
    public void MarkAsVoided(string? reason, Guid? updatedBy = null)
    {
        if (Status != TransactionStatus.Authorized && Status != TransactionStatus.Completed)
            throw new InvalidOperationException($"Cannot void transaction in status {Status}. Only Authorized or Completed transactions can be voided.");
        
        var timeSinceCreation = DateTime.UtcNow - CreatedAt;
        if (timeSinceCreation.TotalHours > 24)
            throw new InvalidOperationException("Cannot void transaction after EOD (24 hours). Use refund instead.");
        
        Status = TransactionStatus.Voided;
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
        if (Status != TransactionStatus.Completed)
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
        
        // Determine status based on total refunds
        if (TotalRefundedAmount >= Amount)
            Status = TransactionStatus.Refunded;
        else
            Status = TransactionStatus.PartiallyRefunded;
        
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
}


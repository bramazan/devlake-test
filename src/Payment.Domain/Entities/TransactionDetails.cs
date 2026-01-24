using System.Net;
using Payment.Domain.Common;
using Payment.Domain.Enums;
using System.Text.Json;

namespace Payment.Domain.Entities;

/// <summary>
/// Extended transaction details for 3D Secure, error info, and provider metadata.
/// This is a 1:1 optional relationship with Transaction (created when needed).
/// </summary>
public class TransactionDetails : BaseEntity
{
    /// <summary>Foreign key to Transaction (also the primary key)</summary>
    public Guid TransactionId { get; private set; }
    
    // 3D Secure Fields
    public SecureType? SecureType { get; private set; }
    public string? MdStatus { get; private set; } // 0-9
    public string? Md { get; private set; } // The 3D Secure token
    public string? Cavv { get; private set; }
    public string? Eci { get; private set; }
    public string? Xid { get; private set; }
    public string? ThreeDsServerTransId { get; private set; }
    public string? RequestHash { get; private set; }
    
    // Error Fields
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    // Provider Reference Fields
    public string? ProviderTransactionId { get; private set; }
    public string? AuthCode { get; private set; }
    public string? HostReference { get; private set; }
    
    // IP Address (matches PostgreSQL inet type)
    public IPAddress? IpAddress { get; private set; }
    
    // Metadata (JSONB)
    public string? CustomData { get; private set; }
    public string? ProviderRawResponse { get; private set; }
    
    // Navigation
    public Transaction Transaction { get; private set; } = null!;
    
    private TransactionDetails() { } // For EF Core
    
    public static TransactionDetails Create(Guid transactionId)
    {
        return new TransactionDetails
        {
            Id = transactionId, // Same as TransactionId for 1:1 relationship
            TransactionId = transactionId
        };
    }
    
    // 3D Secure Methods
    public void InitThreeDS(SecureType secureType)
    {
        SecureType = secureType;
    }
    
    public void SetThreeDSecureData(string? cavv, string? eci, string? xid, string? mdStatus, string? md, string? threeDsServerTransId = null)
    {
        Cavv = cavv;
        Eci = eci;
        Xid = xid;
        MdStatus = mdStatus;
        Md = md;
        ThreeDsServerTransId = threeDsServerTransId;
    }
    
    public void SetRequestHash(string hash)
    {
        RequestHash = hash;
    }
    

    
    public void SetError(string errorCode, string errorMessage)
    {
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }
    
    public void SetProviderReferences(string? providerTransactionId, string? authCode, string? hostReference)
    {
        ProviderTransactionId = providerTransactionId;
        AuthCode = authCode;
        HostReference = hostReference;
    }
    
    public void SetIpAddress(string ipAddress)
    {
        if (IPAddress.TryParse(ipAddress, out var ip))
        {
            IpAddress = ip;
        }
    }
    
    public void SetCustomData(object customData)
    {
        CustomData = JsonSerializer.Serialize(customData);
    }
    
    public void SetProviderRawResponse(string rawResponse)
    {
        ProviderRawResponse = rawResponse;
    }
}

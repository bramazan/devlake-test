using Payment.Contract.Common;
using Payment.Contract.V1.Transactions;

namespace Payment.Application.Interfaces;

/// <summary>
/// Ortak işlem sorgulama servisi - tüm connector'lar için
/// </summary>
public interface IQueryService
{
    /// <summary>
    /// Transaction ID ile işlem sorgulama
    /// </summary>
    Task<Result<QueryTransactionResponse>> QueryTransactionAsync(
        Guid transactionId,
        CancellationToken ct = default);
    
    /// <summary>
    /// Order ID ile işlem sorgulama
    /// </summary>
    Task<Result<QueryTransactionResponse>> QueryByOrderIdAsync(
        string orderId,
        Guid merchantId,
        CancellationToken ct = default);
}

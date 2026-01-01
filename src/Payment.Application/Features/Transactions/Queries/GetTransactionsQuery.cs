using MediatR;
using Payment.Domain.Common;
using Payment.Application.Features.Transactions.DTOs;
using Payment.Application.Models;
using Payment.Domain.Enums;

namespace Payment.Application.Features.Transactions.Queries;

public class GetTransactionsQuery : IRequest<Result<PagedResult<TransactionDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    
    // Filters
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public TransactionStatus? Status { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public Guid? MerchantId { get; set; }
    public string? BasketId { get; set; }
}

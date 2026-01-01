using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Domain.Common;
using Payment.Application.Features.Transactions.DTOs;
using Payment.Application.Interfaces;
using Payment.Application.Models;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Payment.Application.Features.Transactions.Queries;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, Result<PagedResult<TransactionDto>>>
{
    private readonly IAppDbContext _dbContext;

    public GetTransactionsQueryHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<PagedResult<TransactionDto>>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Transactions.AsNoTracking().AsQueryable();

        // Apply Filters
        if (request.MerchantId.HasValue)
        {
            query = query.Where(t => t.MerchantId == request.MerchantId.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt <= request.EndDate.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(t => t.Status == request.Status.Value);
        }

        if (request.MinAmount.HasValue)
        {
            query = query.Where(t => t.Amount >= request.MinAmount.Value);
        }

        if (request.MaxAmount.HasValue)
        {
            query = query.Where(t => t.Amount <= request.MaxAmount.Value);
        }

        if (!string.IsNullOrEmpty(request.BasketId))
        {
            query = query.Where(t => t.BasketId == request.BasketId);
        }

        // Sorting (Default: CreatedAt Desc)
        query = query.OrderByDescending(t => t.CreatedAt);

        // Pagination
        var totalCount = await query.CountAsync(cancellationToken);
        
        var maxPageSize = 100;
        var pageSize = request.PageSize > maxPageSize ? maxPageSize : request.PageSize;
        if (pageSize < 1) pageSize = 10;
        var page = request.Page < 1 ? 1 : request.Page;

        var items = await query
            .Include(t => t.Details)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                MerchantId = t.MerchantId,
                MerchantName = t.Merchant.Name, // Assuming navigation property exists
                BasketId = t.BasketId,
                Amount = t.Amount,
                Currency = t.Currency,
                Status = t.Status,
                CardHolderName = t.CardHolderName,
                MaskedCardNumber = t.MaskedCardNumber,
                CardBrand = t.CardBrand.ToString(),
                CreatedAt = t.CreatedAt,
                ErrorMessage = t.Details != null ? t.Details.ErrorMessage : null
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<TransactionDto>(items, totalCount, page, pageSize);

        return Result<PagedResult<TransactionDto>>.Success(result);
    }
}

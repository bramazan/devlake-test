using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Application.Features.Merchants.Commands.DeleteMerchant;

public class DeleteMerchantCommandHandler : IRequestHandler<DeleteMerchantCommand, Result<bool>>
{
    private readonly IAppDbContext _dbContext;

    public DeleteMerchantCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<bool>> Handle(DeleteMerchantCommand command, CancellationToken cancellationToken)
    {
        var merchant = await _dbContext.Merchants
            .FirstOrDefaultAsync(m => m.Id == command.Id, cancellationToken);

        if (merchant == null)
        {
            return Result<bool>.Failure("Merchant not found.");
        }

        _dbContext.Merchants.Remove(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
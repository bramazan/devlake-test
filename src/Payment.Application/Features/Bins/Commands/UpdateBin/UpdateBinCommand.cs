using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Payment.Application.Features.Bins.Commands.UpdateBin;

public record UpdateBinCommand(
    Guid Id,
    long BinRangeMin,
    long BinRangeMax,
    string BankCode,
    string CardBrand,
    string CardType,
    bool IsCommercial,
    bool IsTurkish
) : IRequest<Result<Guid>>;

public class UpdateBinCommandHandler : IRequestHandler<UpdateBinCommand, Result<Guid>>
{
    private readonly IAppDbContext _context;

    public UpdateBinCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(UpdateBinCommand request, CancellationToken cancellationToken)
    {
        var bin = await _context.Bins.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (bin == null)
        {
            return Result<Guid>.Failure("Bin not found.", "Bin.NotFound", "NotFound");
        }

        // Check for overlapping ranges (excluding current bin)
        var overlappingRange = await _context.Bins
            .Where(b => b.Id != request.Id &&
                (
                    (request.BinRangeMin >= b.BinRangeMin && request.BinRangeMin <= b.BinRangeMax) ||
                    (request.BinRangeMax >= b.BinRangeMin && request.BinRangeMax <= b.BinRangeMax) ||
                    (request.BinRangeMin <= b.BinRangeMin && request.BinRangeMax >= b.BinRangeMax)
                )
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (overlappingRange != null)
        {
            return Result<Guid>.Failure(
                $"BIN range {request.BinRangeMin}-{request.BinRangeMax} overlaps with existing range {overlappingRange.BinRangeMin}-{overlappingRange.BinRangeMax}.",
                "Bin.RangeOverlap",
                "Conflict");
        }

        bin.Update(
            request.BinRangeMin,
            request.BinRangeMax,
            request.BankCode,
            request.CardBrand,
            request.CardType,
            request.IsCommercial,
            request.IsTurkish);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

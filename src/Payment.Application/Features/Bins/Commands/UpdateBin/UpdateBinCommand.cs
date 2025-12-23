using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Payment.Domain.Enums;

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
        var bin = await _context.BinCodes.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (bin == null)
        {
            return Result<Guid>.Failure("Bin not found.", "Bin.NotFound", "NotFound");
        }

        // Check for overlapping ranges (excluding current bin)
        var overlappingRange = await _context.BinCodes
            .Where(b => b.Id != request.Id &&
                (
                    ((int)request.BinRangeMin >= b.BinMin && (int)request.BinRangeMin <= b.BinMax) ||
                    ((int)request.BinRangeMax >= b.BinMin && (int)request.BinRangeMax <= b.BinMax) ||
                    ((int)request.BinRangeMin <= b.BinMin && (int)request.BinRangeMax >= b.BinMax)
                )
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (overlappingRange != null)
        {
            return Result<Guid>.Failure(
                $"BIN range {request.BinRangeMin}-{request.BinRangeMax} overlaps with existing range {overlappingRange.BinMin}-{overlappingRange.BinMax}.",
                "Bin.RangeOverlap",
                "Conflict");
        }

        bin.Update(
            (int)request.BinRangeMin,
            (int)request.BinRangeMax,
            request.BankCode,
            null, // BankName
            Enum.TryParse<CardType>(request.CardType, out var ct) ? ct : null,
            CardAssociation.Visa,
            Enum.TryParse<CardBrand>(request.CardBrand, out var cb) ? cb : null,
            request.IsCommercial);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

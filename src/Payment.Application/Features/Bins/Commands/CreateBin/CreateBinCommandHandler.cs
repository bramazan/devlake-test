using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.Features.Bins.Commands.CreateBin;

public class CreateBinCommandHandler : IRequestHandler<CreateBinCommand, Result<Guid>>
{
    private readonly IAppDbContext _context;

    public CreateBinCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateBinCommand request, CancellationToken cancellationToken)
    {
        // Check for overlapping ranges
        var overlappingRange = await _context.BinCodes
            .Where(b =>
                // Check if new range overlaps with existing range
                ((int)request.BinRangeMin >= b.BinMin && (int)request.BinRangeMin <= b.BinMax) ||
                ((int)request.BinRangeMax >= b.BinMin && (int)request.BinRangeMax <= b.BinMax) ||
                ((int)request.BinRangeMin <= b.BinMin && (int)request.BinRangeMax >= b.BinMax)
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (overlappingRange != null)
        {
            return Result<Guid>.Failure(
                $"BIN range {request.BinRangeMin}-{request.BinRangeMax} overlaps with existing range {overlappingRange.BinMin}-{overlappingRange.BinMax}.",
                "Bin.RangeOverlap",
                "Conflict");
        }

        var bin = new BinCode(
            (int)request.BinRangeMin,
            (int)request.BinRangeMax,
            request.BankCode,
            null, // BankName
            Enum.TryParse<CardType>(request.CardType, out var ct) ? ct : null,
            CardAssociation.Visa, // Default
            Enum.TryParse<CardBrand>(request.CardBrand, out var cb) ? cb : null,
            request.IsCommercial);

        _context.BinCodes.Add(bin);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;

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
        var overlappingRange = await _context.Bins
            .Where(b =>
                // Check if new range overlaps with existing range
                (request.BinRangeMin >= b.BinRangeMin && request.BinRangeMin <= b.BinRangeMax) ||
                (request.BinRangeMax >= b.BinRangeMin && request.BinRangeMax <= b.BinRangeMax) ||
                (request.BinRangeMin <= b.BinRangeMin && request.BinRangeMax >= b.BinRangeMax)
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (overlappingRange != null)
        {
            return Result<Guid>.Failure(
                $"BIN range {request.BinRangeMin}-{request.BinRangeMax} overlaps with existing range {overlappingRange.BinRangeMin}-{overlappingRange.BinRangeMax}.",
                "Bin.RangeOverlap",
                "Conflict");
        }

        var bin = new Bin(
            request.BinRangeMin,
            request.BinRangeMax,
            request.BankCode,
            request.CardBrand,
            request.CardType,
            request.IsCommercial,
            request.IsTurkish);

        _context.Bins.Add(bin);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

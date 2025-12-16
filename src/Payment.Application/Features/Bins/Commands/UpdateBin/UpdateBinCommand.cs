using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Payment.Application.Features.Bins.Commands.UpdateBin;

public record UpdateBinCommand(
    string BinCode,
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
        var bin = await _context.Bins.FirstOrDefaultAsync(b => b.BinCode == request.BinCode, cancellationToken);
        if (bin == null)
        {
            return Result<Guid>.Failure("Bin not found.", "Bin.NotFound", "NotFound");
        }

        bin.Update(request.BankCode, request.CardBrand, request.CardType, request.IsCommercial, request.IsTurkish);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

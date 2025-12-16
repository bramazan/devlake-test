using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Microsoft.EntityFrameworkCore;

namespace Payment.Application.Features.Bins.Commands.DeleteBin;

public record DeleteBinCommand(string BinCode) : IRequest<Result<Unit>>;

public class DeleteBinCommandHandler : IRequestHandler<DeleteBinCommand, Result<Unit>>
{
    private readonly IAppDbContext _context;

    public DeleteBinCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Unit>> Handle(DeleteBinCommand request, CancellationToken cancellationToken)
    {
        var bin = await _context.Bins.FirstOrDefaultAsync(b => b.BinCode == request.BinCode, cancellationToken);
        if (bin == null)
        {
             return Result<Unit>.Failure("Bin not found.", "Bin.NotFound", "NotFound");
        }

        _context.Bins.Remove(bin);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}

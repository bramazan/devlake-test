using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Microsoft.EntityFrameworkCore;

namespace Payment.Application.Features.Bins.Commands.DeleteBin;

public record DeleteBinCommand(Guid Id) : IRequest<Result<Unit>>;

public class DeleteBinCommandHandler : IRequestHandler<DeleteBinCommand, Result<Unit>>
{
    private readonly IAppDbContext _context;

    public DeleteBinCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Unit>> Handle(DeleteBinCommand request, CancellationToken cancellationToken)
    {
        var bin = await _context.BinCodes.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (bin == null)
        {
             return Result<Unit>.Failure("Bin not found.", "Bin.NotFound", "NotFound");
        }

        _context.BinCodes.Remove(bin);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}

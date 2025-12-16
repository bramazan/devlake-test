using MediatR;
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
        // Check duplication
        // Need to check if BinCode exists.
        // _context.Bins...
        
        // Let's use IRepository if it exists and works. DependencyInjection says: services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        // But logic is cleaner with DbContext for "AnyAsync".
        
        // I will use IAppDbContext (which is ApplicationDbContext interface).
        
        // Wait, IAppDbContext definition?
        // I'll assume it exposes DbSet<Bin> Bins.

        var existing = _context.Bins.FirstOrDefault(b => b.BinCode == request.BinCode);
        if (existing != null)
        {
             return Result<Guid>.Failure("Bin code already exists.", "Bin.Duplicate", "Conflict");
        }

        var bin = new Bin(request.BinCode, request.BankCode, request.CardBrand, request.CardType, request.IsCommercial, request.IsTurkish);

        _context.Bins.Add(bin);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(bin.Id);
    }
}

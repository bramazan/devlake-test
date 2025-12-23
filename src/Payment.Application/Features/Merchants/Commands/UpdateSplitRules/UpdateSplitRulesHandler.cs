using MediatR;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;

namespace Payment.Application.Features.Merchants.Commands.UpdateSplitRules;

public class UpdateSplitRulesHandler : IRequestHandler<UpdateSplitRulesCommand, Result<bool>>
{
    private readonly IRepository<Merchant> _merchantRepository;
    private readonly IAppDbContext _dbContext;

    public UpdateSplitRulesHandler(IRepository<Merchant> merchantRepository, IAppDbContext dbContext)
    {
        _merchantRepository = merchantRepository;
        _dbContext = dbContext;
    }

    public async Task<Result<bool>> Handle(UpdateSplitRulesCommand command, CancellationToken cancellationToken)
    {
        // SplitRules functionality removed per DBML alignment - this feature needs redesign
        return Result<bool>.Failure(
            "SplitRules feature is currently not supported", 
            ErrorCodes.InvalidRequest, 
            ErrorCategories.Validation);
    }
}

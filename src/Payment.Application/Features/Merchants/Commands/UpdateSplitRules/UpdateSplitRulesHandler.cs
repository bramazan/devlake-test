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
        var merchant = await _merchantRepository.GetByIdAsync(command.MerchantId, cancellationToken);
        if (merchant == null)
        {
            return Result<bool>.Failure("Merchant not found", ErrorCodes.MerchantNotFound, ErrorCategories.NotFound);
        }

        // Clear existing (Simple replacement strategy)
        merchant.ClearSplitRules();

        foreach (var ruleDto in command.Request.Rules)
        {
            // Optional: Validation of ruleDto fields
            try
            {
                var rule = new SplitRule(
                    (SplitRuleType)ruleDto.Type, 
                    ruleDto.FixedAmount, 
                    ruleDto.Percentage, 
                    ruleDto.ReceiverRole);
                
                merchant.AddSplitRule(rule);
            }
            catch (ArgumentException ex)
            {
                 return Result<bool>.Failure(ex.Message, ErrorCodes.InvalidRequest, ErrorCategories.Validation);
            }
        }

        _merchantRepository.Update(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}

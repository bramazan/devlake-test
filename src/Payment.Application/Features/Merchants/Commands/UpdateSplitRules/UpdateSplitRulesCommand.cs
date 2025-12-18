using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Commands.UpdateSplitRules;

public record UpdateSplitRulesCommand(Guid MerchantId, UpdateSplitRulesRequest Request) : IRequest<Result<bool>>;

using MediatR;
using Payment.Contract.Common;

namespace Payment.Application.Features.Merchants.Commands.DeleteMerchant;

public record DeleteMerchantCommand(Guid Id) : IRequest<Result<bool>>;
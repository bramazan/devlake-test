using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Commands.UpdateMerchant;

public record UpdateMerchantCommand(UpdateMerchantRequest Request) : IRequest<Result<MerchantResponse>>;
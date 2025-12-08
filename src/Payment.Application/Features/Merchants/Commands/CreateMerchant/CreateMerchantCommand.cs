using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Commands.CreateMerchant;

public record CreateMerchantCommand(CreateMerchantRequest Request) : IRequest<Result<MerchantResponse>>;
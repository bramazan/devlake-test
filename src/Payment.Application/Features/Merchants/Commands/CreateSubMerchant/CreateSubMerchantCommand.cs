using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Commands.CreateSubMerchant;

public record CreateSubMerchantCommand(Guid ParentId, CreateSubMerchantRequest Request) : IRequest<Result<MerchantResponse>>;

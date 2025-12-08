using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Queries.GetMerchantById;

public record GetMerchantByIdQuery(Guid Id) : IRequest<Result<MerchantResponse>>;
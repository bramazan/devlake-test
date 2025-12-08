using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Queries.GetMerchants;

public record GetMerchantsQuery : IRequest<Result<List<MerchantResponse>>>;
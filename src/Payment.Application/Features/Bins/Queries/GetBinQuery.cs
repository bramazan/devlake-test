using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Bins;

namespace Payment.Application.Features.Bins.Queries;

public record GetBinQuery(string BinNumber) : IRequest<Result<BinResponse>>;
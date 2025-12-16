using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Installments;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Features.Installments.Queries;

public record GetInstallmentsQuery(string BinNumber, decimal Price, string Currency) : IRequest<Result<InstallmentResponse>>;
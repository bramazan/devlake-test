using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.Init3DPayment;

public record Init3DPaymentCommand(Init3DPaymentRequest Request) : IRequest<Result<InitThreeDSecureResponse>>;

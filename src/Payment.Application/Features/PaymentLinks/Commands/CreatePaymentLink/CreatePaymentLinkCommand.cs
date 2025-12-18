using MediatR;
using MediatR;
using MediatR;
using Payment.Contract.Common;
using Payment.Domain.Enums;

namespace Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;

public record CreatePaymentLinkCommand : IRequest<Result<CreatePaymentLinkDto>>
{
    public Guid MerchantId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "TRY";
    public string Description { get; init; } = default!;
    public DateTime? ExpiryDate { get; init; }
    public bool InstallmentEnabled { get; init; }
    public string? ReferenceNumber { get; init; }
}

public record CreatePaymentLinkDto(
    string LinkToken,
    string PaymentUrl,
    DateTime? ExpiryDate,
    PaymentLinkStatus Status,
    decimal Amount,
    string Currency,
    string Description
);

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using ContractV1 = Payment.Contract.V1.Payments;
using DomainModel = Payment.Domain.Models;
using DomainInterfaces = Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Processing;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Facade implementation of IPaymentService that delegates to specialized services.
/// This replaces the previous "God Class" implementation.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly INonThreeDPaymentService _paymentProcessor;
    private readonly DomainInterfaces.IThreeDSecureService _threeDSecureService;
    private readonly IVoidService _voidService;
    private readonly ICaptureService _captureService;
    private readonly IRefundService _refundService;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        INonThreeDPaymentService paymentProcessor,
        DomainInterfaces.IThreeDSecureService threeDSecureService,
        IVoidService voidService,
        ICaptureService captureService,
        IRefundService refundService,
        ILogger<PaymentService> logger)
    {
        _paymentProcessor = paymentProcessor;
        _threeDSecureService = threeDSecureService;
        _voidService = voidService;
        _captureService = captureService;
        _refundService = refundService;
        _logger = logger;
    }

    public Task<Result<ContractV1.PaymentResponse>> ProcessPaymentAsync(ContractV1.PaymentContractRequest request, CancellationToken ct = default)
        => _paymentProcessor.ProcessPaymentAsync(request, ct);

    public Task<Result<ContractV1.PaymentResponse>> GetPaymentStatusAsync(Guid transactionId, CancellationToken ct = default)
        => _paymentProcessor.GetPaymentStatusAsync(transactionId, ct);

    public async Task<Result<ContractV1.InitThreeDSecureResponse>> InitThreeDSecureAsync(
        Guid transactionId, 
        ContractV1.InitThreeDSecureRequest request, 
        CancellationToken ct = default)
    {
        try
        {
            var domainRequest = new DomainModel.InitThreeDSecureRequest
            {
                TransactionId = transactionId.ToString(),
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl,
                Card = request.Card != null ? new DomainModel.CardInfo 
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                } : null
            };

            var result = await _threeDSecureService.InitializeAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Success(new ContractV1.InitThreeDSecureResponse
                {
                    Success = result.Data.Success,
                    ThreeDSessionId = result.Data.ThreeDSessionId,
                    Method = result.Data.Method.ToString(),
                    RedirectUrl = result.Data.RedirectUrl,
                    HtmlContent = result.Data.HtmlContent,
                    ExpiresAt = result.Data.ExpiresAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Secure init failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3DS for transaction {TransactionId}", transactionId);
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.InitThreeDSecureResponse>> Init3DPaymentAsync(
        ContractV1.Init3DPaymentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            // Map Contract to Domain
            var domainRequest = new DomainModel.Init3DPaymentRequest
            {
                MerchantId = request.MerchantId,
                Amount = new Domain.ValueObjects.Money(request.Amount.Amount, request.Amount.Currency),
                Installment = request.Installment,
                Card = request.Card != null ? new DomainModel.CardInfo 
                {
                    HolderName = request.Card.HolderName,
                    Number = request.Card.Number,
                    ExpireMonth = request.Card.ExpireMonth,
                    ExpireYear = request.Card.ExpireYear,
                    Cvv = request.Card.Cvv
                } : null,
                Buyer = request.Buyer != null ? new DomainModel.BuyerInfo 
                {
                    Id = request.Buyer.Id,
                    Name = request.Buyer.Name,
                    Surname = request.Buyer.Surname,
                    IdentityNumber = request.Buyer.IdentityNumber,
                    Email = request.Buyer.Email,
                    Phone = request.Buyer.Phone,
                    IpAddress = request.Buyer.IpAddress
                } : null,
                BasketItems = request.BasketItems?.Select(item => new DomainModel.BasketItemInfo
                {
                    Id = item.Id,
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Price = new Domain.ValueObjects.Money(item.Price, request.Amount.Currency)
                }).ToList(),
                BillingAddress = request.BillingAddress != null ? new DomainModel.AddressInfo 
                {
                    ContactName = request.BillingAddress.ContactName,
                    City = request.BillingAddress.City,
                    Country = request.BillingAddress.Country,
                    Address = request.BillingAddress.Address,
                    PostalCode = request.BillingAddress.PostalCode
                } : null,
                ShippingAddress = request.ShippingAddress != null ? new DomainModel.AddressInfo 
                {
                    ContactName = request.ShippingAddress.ContactName,
                    City = request.ShippingAddress.City,
                    Country = request.ShippingAddress.Country,
                    Address = request.ShippingAddress.Address,
                    PostalCode = request.ShippingAddress.PostalCode
                } : null,
                ExternalId = request.ExternalId,
                BasketId = request.BasketId,
                Description = request.Description,
                CallbackUrl = request.CallbackUrl,
                CancelUrl = request.CancelUrl
            };

            var result = await _threeDSecureService.Init3DPaymentAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.InitThreeDSecureResponse>.Success(new ContractV1.InitThreeDSecureResponse
                {
                    Success = result.Data.Success,
                    ThreeDSessionId = result.Data.ThreeDSessionId,
                    Method = result.Data.Method.ToString(),
                    RedirectUrl = result.Data.RedirectUrl,
                    HtmlContent = result.Data.HtmlContent,
                    ExpiresAt = result.Data.ExpiresAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Payment init failed",
                ErrorCategories.SystemError
            );
        }
         catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing 3D payment for merchant {MerchantId}", request.MerchantId);
            return Result<ContractV1.InitThreeDSecureResponse>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.ThreeDSecureCallbackResult>> ProcessThreeDSecureCallbackAsync(
        string sessionId,
        string? mdStatus,
        string? cavv,
        string? eci,
        string? xid,
        string? md, // Added MD
        string? hash,
        CancellationToken ct = default)
    {
         try
        {
            var domainRequest = new DomainModel.Complete3DSecureRequest
            {
                SessionId = sessionId,
                MdStatus = mdStatus,
                Cavv = cavv,
                Eci = eci,
                Xid = xid,
                Md = md, // Added MD
                Hash = hash
            };

            var result = await _threeDSecureService.ProcessCallbackAsync(domainRequest, ct);

            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.ThreeDSecureCallbackResult>.Success(new ContractV1.ThreeDSecureCallbackResult
                {
                    Success = result.Data.Success,
                    TransactionId = result.Data.TransactionId,
                    ErrorCode = result.Data.ErrorCode,
                    ErrorMessage = result.Data.ErrorMessage,
                    RedirectUrl = "/payment/result"
                });
            }

            return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Callback processing failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing 3DS callback for session {SessionId}", sessionId);
            return Result<ContractV1.ThreeDSecureCallbackResult>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
        }
    }

    public async Task<Result<ContractV1.Complete3DSecureResponse>> Complete3DSecureAsync(
        Guid transactionId,
        CancellationToken ct = default)
    {
         try
        {
            var result = await _threeDSecureService.CompleteAsync(new DomainModel.Complete3DSecureRequest { TransactionId = transactionId.ToString() }, ct);
            
            if (result.IsSuccess && result.Data != null)
            {
                return Result<ContractV1.Complete3DSecureResponse>.Success(new ContractV1.Complete3DSecureResponse
                {
                    TransactionId = Guid.Parse(result.Data.TransactionId),
                    Status = result.Data.Status,
                    Message = result.Data.Message,
                    ProvisionCode = result.Data.ProvisionCode,
                    CompletedAt = result.Data.CompletedAt ?? DateTime.UtcNow
                });
            }
            
            return Result<ContractV1.Complete3DSecureResponse>.Failure(
                result.ErrorCode ?? ErrorCodes.GeneralError,
                result.ErrorMessage ?? "3D Complete failed",
                ErrorCategories.SystemError
            );
        }
        catch (Exception ex)
        {
             _logger.LogError(ex, "Error completing 3DS for transaction {TransactionId}", transactionId);
             return Result<ContractV1.Complete3DSecureResponse>.Failure(ErrorCodes.SystemError, ex.Message, ErrorCategories.SystemError);
        }
    }

    public Task<Result<ContractV1.VoidTransactionResponse>> VoidTransactionAsync(Guid transactionId, string? reason, CancellationToken ct = default)
        => _voidService.VoidTransactionAsync(transactionId, reason, ct);

    public Task<Result<ContractV1.CaptureTransactionResponse>> CaptureTransactionAsync(Guid transactionId, decimal? amount, string? currency, string? reason, CancellationToken ct = default)
        => _captureService.CaptureTransactionAsync(transactionId, amount, currency, reason, ct);

    public Task<Result<ContractV1.RefundTransactionResponse>> RefundTransactionAsync(Guid transactionId, decimal? amount, string? currency, string? reason, CancellationToken ct = default)
        => _refundService.RefundTransactionAsync(transactionId, amount, currency, reason, ct);

    /// <summary>
    /// Maps internal error codes to error groups for client-side handling.
    /// Exposing this if needed by other components, although logic is now mostly inside sub-services.
    /// </summary>
    public static string? MapErrorCategory(string? errorCode)
    {
       // Delegating to NonThreeDPaymentService implementation if strict single source is needed,
       // or keeping copy here for static utility access if widely used.
       // For now, simple logic is fine to duplicate or move to a shared Utility class.
       if (string.IsNullOrEmpty(errorCode)) return null;
        
        return errorCode switch
        {
            "CARD_EXPIRED" or "INVALID_CARD" or "LOST_CARD" or "STOLEN_CARD" or "INSUFFICIENT_FUNDS" or "PAYMENT_DECLINED" => "CARD_ERROR",
            "INVALID_REQUEST" or "VALIDATION_ERROR" or "INVALID_AMOUNT" or "INVALID_CURRENCY" => "VALIDATION_ERROR",
            "FRAUD_DETECTED" or "HIGH_RISK" or "BLOCKED_CARD" => "FRAUD_ERROR",
            "CONNECTOR_ERROR" or "BANK_ERROR" or "TIMEOUT" => "CONNECTOR_ERROR",
            "SYSTEM_ERROR" or "CONFIGURATION_ERROR" => "SYSTEM_ERROR",
            _ => "UNKNOWN"
        };
    }
}

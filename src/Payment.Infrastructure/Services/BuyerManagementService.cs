using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Models;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Centralized service for buyer and address management.
/// Eliminates code duplication in buyer/address creation across payment flows.
/// </summary>
public class BuyerManagementService : IBuyerManagementService
{
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<BuyerManagementService> _logger;

    public BuyerManagementService(
        IAppDbContext dbContext,
        ILogger<BuyerManagementService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Buyer?> CreateBuyerWithAddressesAsync(
        ContractV1.BuyerDto? buyerInfo,
        ContractV1.AddressInfo? billingAddress,
        ContractV1.AddressInfo? shippingAddress,
        Guid transactionId,
        CancellationToken ct = default)
    {
        // Return null if no buyer info provided
        if (buyerInfo == null)
        {
            _logger.LogDebug("No buyer information provided for transaction {TransactionId}", transactionId);
            return null;
        }

        // 1. Create Buyer entity
        var buyer = new Buyer(
            email: buyerInfo.Email,
            phone: buyerInfo.Phone,
            ipAddress: buyerInfo.IpAddress,
            transactionId: transactionId,
            externalBuyerId: buyerInfo.Id,
            name: buyerInfo.Name,
            surname: buyerInfo.Surname,
            identityNumber: buyerInfo.IdentityNumber
        );

        // 2. Create and attach Billing Address if provided
        if (billingAddress != null)
        {
            var billingAddr = new Address(
                AddressType.Billing,
                billingAddress.City ?? "34", // Default Istanbul
                billingAddress.Address ?? "Unknown",
                billingAddress.ContactName,
                billingAddress.PostalCode
            );

            _dbContext.Addresses.Add(billingAddr);
            buyer.SetBillingAddress(billingAddr);

            _logger.LogDebug(
                "Billing address created for transaction {TransactionId}, City: {City}",
                transactionId, billingAddress.City);
        }

        // 3. Create and attach Shipping Address if provided
        if (shippingAddress != null)
        {
            var shippingAddr = new Address(
                AddressType.Shipping,
                shippingAddress.City ?? "34", // Default Istanbul
                shippingAddress.Address ?? "Unknown",
                shippingAddress.ContactName,
                shippingAddress.PostalCode
            );

            _dbContext.Addresses.Add(shippingAddr);
            buyer.SetShippingAddress(shippingAddr);

            _logger.LogDebug(
                "Shipping address created for transaction {TransactionId}, City: {City}",
                transactionId, shippingAddress.City);
        }

        // 4. Add buyer to context
        _dbContext.Buyers.Add(buyer);

        _logger.LogInformation(
            "Buyer created for transaction {TransactionId}, Email: {Email}, IP: {IP}",
            transactionId, buyer.Email, buyer.IpAddress);

        return buyer;
    }

    public async Task<Buyer?> CreateBuyerWithAddressesAsync(
        BuyerInfo? buyerInfo,
        AddressInfo? billingAddress,
        AddressInfo? shippingAddress,
        Guid transactionId,
        CancellationToken ct = default)
    {
        // Return null if no buyer info provided
        if (buyerInfo == null)
        {
            _logger.LogDebug("No buyer (Domain) information provided for transaction {TransactionId}", transactionId);
            return null;
        }

        // 1. Create Buyer entity
        var buyer = new Buyer(
            email: buyerInfo.Email,
            phone: buyerInfo.Phone,
            ipAddress: buyerInfo.IpAddress,
            transactionId: transactionId,
            externalBuyerId: buyerInfo.Id,
            name: buyerInfo.Name,
            surname: buyerInfo.Surname,
            identityNumber: buyerInfo.IdentityNumber
        );

        // 2. Create and attach Billing Address if provided
        if (billingAddress != null)
        {
            var billingAddr = new Address(
                AddressType.Billing,
                billingAddress.City ?? "34", // Default Istanbul
                billingAddress.Address ?? "Unknown",
                billingAddress.ContactName,
                billingAddress.PostalCode
            );

            _dbContext.Addresses.Add(billingAddr);
            buyer.SetBillingAddress(billingAddr);

            _logger.LogDebug(
                "Billing address (Domain) created for transaction {TransactionId}, City: {City}",
                transactionId, billingAddress.City);
        }

        // 3. Create and attach Shipping Address if provided
        if (shippingAddress != null)
        {
            var shippingAddr = new Address(
                AddressType.Shipping,
                shippingAddress.City ?? "34", // Default Istanbul
                shippingAddress.Address ?? "Unknown",
                shippingAddress.ContactName,
                shippingAddress.PostalCode
            );

            _dbContext.Addresses.Add(shippingAddr);
            buyer.SetShippingAddress(shippingAddr);

            _logger.LogDebug(
                "Shipping address (Domain) created for transaction {TransactionId}, City: {City}",
                transactionId, shippingAddress.City);
        }

        // 4. Add buyer to context
        _dbContext.Buyers.Add(buyer);

        _logger.LogInformation(
            "Buyer (Domain) created for transaction {TransactionId}, Email: {Email}, IP: {IP}",
            transactionId, buyer.Email, buyer.IpAddress);

        return buyer;
    }
}

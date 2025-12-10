using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class PaymentRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public string MerchantId { get; set; } = string.Empty;
    public Money Amount { get; set; } = null!;
    public int Installment { get; set; } = 1;
    public CardInfo Card { get; set; } = null!;
    public CustomerInfo? Customer { get; set; }
    public OrderInfo? Order { get; set; }
    public AddressInfo? BillingAddress { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

public class CardInfo
{
    public string HolderName { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string ExpireMonth { get; set; } = string.Empty;
    public string ExpireYear { get; set; } = string.Empty;
    public string Cvv { get; set; } = string.Empty;
}

public class CustomerInfo
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Ip { get; set; }
}

public class OrderInfo
{
    public string? Id { get; set; }
    public string? Description { get; set; }
    public List<OrderItem>? Items { get; set; }
}

public class OrderItem
{
    public string? Name { get; set; }
    public int Quantity { get; set; }
    public Money? Price { get; set; }
}

public class AddressInfo
{
    public string? ContactName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Address { get; set; }
}
namespace Payment.Domain.Models;

public class BuyerInfo
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string IdentityNumber { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string IpAddress { get; set; }
}

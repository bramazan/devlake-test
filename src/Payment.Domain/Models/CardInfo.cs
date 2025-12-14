namespace Payment.Domain.Models;

public class CardInfo
{
    public string HolderName { get; set; }
    public string Number { get; set; }
    public string ExpireMonth { get; set; }
    public string ExpireYear { get; set; }
    public string Cvv { get; set; }
}

namespace Payment.Domain.Enums;

/// <summary>
/// Turkish bank card loyalty programs/brands.
/// </summary>
public enum CardBrand
{
    Bonus = 1,
    Axess = 2,
    World = 3,
    Maximum = 4,
    Cardfinans = 5,
    Paraf = 6,
    Advantage = 7,
    Bankkart = 8,     // Added per DB design v2
    Other = 99        // Renamed from None
}
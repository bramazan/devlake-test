using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Turkish city reference data (81 provinces).
/// Primary key is the city code (e.g., "34" for Istanbul).
/// </summary>
public class City
{
    /// <summary>City code (TCMB standard, e.g., "34" for Istanbul)</summary>
    public string Code { get; private set; } = null!;
    
    /// <summary>City name in Turkish (e.g., "İstanbul")</summary>
    public string Name { get; private set; } = null!;
    
    /// <summary>Country code (ISO 3166-1 alpha-3, defaults to "TUR")</summary>
    public string Country { get; private set; } = "TUR";
    
    /// <summary>Whether this city is active for use</summary>
    public bool IsActive { get; private set; } = true;
    
    // Navigation properties
    public ICollection<Address> Addresses { get; private set; } = new List<Address>();
    
    private City() { } // For EF Core
    
    public static City Create(string code, string name, string country = "TUR")
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("City code is required", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("City name is required", nameof(name));
            
        return new City 
        { 
            Code = code.Trim().PadLeft(2, '0'), 
            Name = name.Trim(), 
            Country = country 
        };
    }
    
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

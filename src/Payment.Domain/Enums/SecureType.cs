namespace Payment.Domain.Enums;

/// <summary>
/// 3D Secure authentication type for card transactions.
/// </summary>
public enum SecureType
{
    /// <summary>Non-3D Secure transaction</summary>
    Non_3d = 0,
    
    /// <summary>3D Secure Version 1.0</summary>
    ThreedsV1 = 1,
    
    /// <summary>3D Secure Version 2.0</summary>
    ThreedsV2 = 2
}

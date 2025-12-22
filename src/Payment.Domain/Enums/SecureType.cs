namespace Payment.Domain.Enums;

/// <summary>
/// 3D Secure authentication type for card transactions.
/// </summary>
public enum SecureType
{
    /// <summary>Non-3D Secure transaction</summary>
    Non3D = 0,
    
    /// <summary>3D Secure Version 1.0</summary>
    ThreeDSv1 = 1,
    
    /// <summary>3D Secure Version 2.0</summary>
    ThreeDSv2 = 2
}

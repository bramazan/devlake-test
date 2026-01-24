using System.Collections.Generic;

namespace Payment.Domain.Models.ThreeDSecure;

/// <summary>
/// 3D Secure callback verileri
/// </summary>
public class ThreeDSecureCallbackData
{
    public string TransactionId { get; set; }
    public string MdStatus { get; set; }
    public string Md { get; set; }  // The 3D Secure token needed for provisioning
    public string Cavv { get; set; }
    public string Eci { get; set; }
    public string Xid { get; set; }
    public string Hash { get; set; }
    public Dictionary<string, string> RawParameters { get; set; }
}

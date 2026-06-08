namespace NaukriClone.Api.Models;

public class OtpVerification : BaseEntity
{
    public string Mobile { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool Used { get; set; }
}

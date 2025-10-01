namespace CarDealershipAPI.DTOs;

public class VerifyOTPRequest
{
    public string Identifier { get; set; } = string.Empty;
    public string OTPCode { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
}

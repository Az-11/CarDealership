namespace CarDealershipAPI.DTOs;

public class VerifyUpdateVehicleRequest
{
    public string Identifier { get; set; } = string.Empty;
    public string OTPCode { get; set; } = string.Empty;
    public UpdateVehicleRequest VehicleData { get; set; } = new();
}

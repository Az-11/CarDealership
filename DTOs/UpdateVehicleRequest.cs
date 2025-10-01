namespace CarDealershipAPI.DTOs;

public class UpdateVehicleRequest
{
    public string? Make { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public decimal? Price { get; set; }
    public string? Color { get; set; }
    public int? Mileage { get; set; }
    public string? Status { get; set; }
}

namespace CarDealershipAPI.Models;

public class Sale
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int CustomerId { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    
    public Vehicle? Vehicle { get; set; }
    public User? Customer { get; set; }
}

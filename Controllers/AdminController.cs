using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarDealershipAPI.Data;
using CarDealershipAPI.Models;
using CarDealershipAPI.Services;
using CarDealershipAPI.DTOs;

namespace CarDealershipAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly OTPService _otpService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AppDbContext context, OTPService otpService, ILogger<AdminController> logger)
    {
        _context = context;
        _otpService = otpService;
        _logger = logger;
    }

    [HttpPost("vehicles")]
    public async Task<ActionResult<Vehicle>> AddVehicle([FromBody] Vehicle vehicle)
    {
        try
        {
            if (await _context.Vehicles.AnyAsync(v => v.VIN == vehicle.VIN))
            {
                return BadRequest(new { message = "Vehicle with this VIN already exists" });
            }

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddVehicle), new { id = vehicle.Id }, vehicle);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding vehicle");
            return StatusCode(500, new { message = "An error occurred while adding the vehicle" });
        }
    }

    [HttpPut("vehicles/{id}")]
    public async Task<ActionResult> UpdateVehicle(int id)
    {
        try
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
            
            if (string.IsNullOrEmpty(userEmail))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var otpCode = await _otpService.GenerateOTP(userEmail, $"UpdateVehicle_{id}");

            return Ok(new { 
                message = "OTP sent successfully. Please verify to complete vehicle update.",
                vehicleId = id,
                email = userEmail,
                purpose = $"UpdateVehicle_{id}",
                note = "Check console for OTP code (simulated delivery)"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating vehicle update");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpPut("vehicles/{id}/verify")]
    public async Task<ActionResult> VerifyUpdateVehicle(int id, [FromBody] VerifyUpdateVehicleRequest request)
    {
        try
        {
            if (!await _otpService.ValidateOTP(request.Identifier, request.OTPCode, $"UpdateVehicle_{id}"))
            {
                return BadRequest(new { message = "Invalid or expired OTP" });
            }

            if (request.VehicleData == null)
            {
                return BadRequest(new { message = "Vehicle data is required" });
            }

            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle not found" });
            }

            if (!string.IsNullOrEmpty(request.VehicleData.Make))
                vehicle.Make = request.VehicleData.Make;
            
            if (!string.IsNullOrEmpty(request.VehicleData.Model))
                vehicle.Model = request.VehicleData.Model;
            
            if (request.VehicleData.Year.HasValue && request.VehicleData.Year.Value > 0)
                vehicle.Year = request.VehicleData.Year.Value;
            
            if (request.VehicleData.Price.HasValue && request.VehicleData.Price.Value > 0)
                vehicle.Price = request.VehicleData.Price.Value;
            
            if (!string.IsNullOrEmpty(request.VehicleData.Color))
                vehicle.Color = request.VehicleData.Color;
            
            if (request.VehicleData.Mileage.HasValue && request.VehicleData.Mileage.Value >= 0)
                vehicle.Mileage = request.VehicleData.Mileage.Value;
            
            if (!string.IsNullOrEmpty(request.VehicleData.Status))
                vehicle.Status = request.VehicleData.Status;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Vehicle updated successfully", vehicle });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating vehicle");
            return StatusCode(500, new { message = "An error occurred while updating the vehicle" });
        }
    }

    [HttpGet("customers")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllCustomers()
    {
        try
        {
            var customers = await _context.Users
                .Where(u => u.Role == "Customer")
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.CreatedAt,
                    PurchaseCount = u.Purchases.Count
                })
                .ToListAsync();

            return Ok(customers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customers");
            return StatusCode(500, new { message = "An error occurred while retrieving customers" });
        }
    }

    [HttpPost("sales/process")]
    public async Task<ActionResult> ProcessSale([FromBody] PurchaseRequest request)
    {
        try
        {
            var sale = await _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.VehicleId == request.VehicleId && s.Status == "Pending");

            if (sale == null)
            {
                return NotFound(new { message = "No pending sale found for this vehicle" });
            }

            sale.Status = "Completed";
            
            if (sale.Vehicle != null)
            {
                sale.Vehicle.Status = "Sold";
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Sale processed successfully", sale });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing sale");
            return StatusCode(500, new { message = "An error occurred while processing the sale" });
        }
    }

    [HttpGet("sales/pending")]
    public async Task<ActionResult<IEnumerable<Sale>>> GetPendingSales()
    {
        try
        {
            var sales = await _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .Where(s => s.Status == "Pending")
                .ToListAsync();

            return Ok(sales);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending sales");
            return StatusCode(500, new { message = "An error occurred while retrieving pending sales" });
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarDealershipAPI.Data;
using CarDealershipAPI.Models;
using CarDealershipAPI.DTOs;
using CarDealershipAPI.Services;
using System.Security.Claims;

namespace CarDealershipAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly OTPService _otpService;
    private readonly ILogger<SalesController> _logger;

    public SalesController(AppDbContext context, OTPService otpService, ILogger<SalesController> logger)
    {
        _context = context;
        _otpService = otpService;
        _logger = logger;
    }

    [HttpPost("purchase")]
    public async Task<ActionResult> InitiatePurchase([FromBody] PurchaseRequest request)
    {
        try
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var vehicle = await _context.Vehicles.FindAsync(request.VehicleId);

            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle not found" });
            }

            if (vehicle.Status != "Available")
            {
                return BadRequest(new { message = "Vehicle is not available for purchase" });
            }

            var otpCode = await _otpService.GenerateOTP(userEmail, $"Purchase_{request.VehicleId}");

            return Ok(new { 
                message = "OTP sent successfully. Please verify to complete purchase.",
                vehicleId = request.VehicleId,
                email = userEmail,
                purpose = $"Purchase_{request.VehicleId}",
                note = "Check console for OTP code (simulated delivery)"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating purchase");
            return StatusCode(500, new { message = "An error occurred while initiating the purchase" });
        }
    }

    [HttpPost("purchase/verify")]
    public async Task<ActionResult<Sale>> VerifyPurchase([FromBody] VerifyOTPRequest otpRequest, [FromQuery] int vehicleId)
    {
        try
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            if (!await _otpService.ValidateOTP(otpRequest.Identifier, otpRequest.OTPCode, $"Purchase_{vehicleId}"))
            {
                return BadRequest(new { message = "Invalid or expired OTP" });
            }

            var vehicle = await _context.Vehicles.FindAsync(vehicleId);

            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle not found" });
            }

            if (vehicle.Status != "Available")
            {
                return BadRequest(new { message = "Vehicle is no longer available" });
            }

            var sale = new Sale
            {
                VehicleId = vehicleId,
                CustomerId = int.Parse(userId),
                SalePrice = vehicle.Price,
                SaleDate = DateTime.UtcNow,
                Status = "Pending"
            };

            vehicle.Status = "Reserved";
            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            var saleWithDetails = await _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == sale.Id);

            return Ok(new { 
                message = "Purchase request submitted successfully. Awaiting admin approval.",
                sale = saleWithDetails 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying purchase");
            return StatusCode(500, new { message = "An error occurred while processing the purchase" });
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<Sale>>> GetPurchaseHistory()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var sales = await _context.Sales
                .Include(s => s.Vehicle)
                .Where(s => s.CustomerId == int.Parse(userId))
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return Ok(sales);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving purchase history");
            return StatusCode(500, new { message = "An error occurred while retrieving purchase history" });
        }
    }
}

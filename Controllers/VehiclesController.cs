using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarDealershipAPI.Data;
using CarDealershipAPI.Models;

namespace CarDealershipAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<VehiclesController> _logger;

    public VehiclesController(AppDbContext context, ILogger<VehiclesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Vehicle>>> GetVehicles(
        [FromQuery] string? make = null,
        [FromQuery] string? model = null,
        [FromQuery] int? minYear = null,
        [FromQuery] int? maxYear = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? status = null)
    {
        try
        {
            var query = _context.Vehicles.AsQueryable();

            if (!string.IsNullOrEmpty(make))
                query = query.Where(v => v.Make.ToLower().Contains(make.ToLower()));

            if (!string.IsNullOrEmpty(model))
                query = query.Where(v => v.Model.ToLower().Contains(model.ToLower()));

            if (minYear.HasValue)
                query = query.Where(v => v.Year >= minYear.Value);

            if (maxYear.HasValue)
                query = query.Where(v => v.Year <= maxYear.Value);

            if (minPrice.HasValue)
                query = query.Where(v => v.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(v => v.Price <= maxPrice.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(v => v.Status.ToLower() == status.ToLower());

            var vehicles = await query.ToListAsync();

            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving vehicles");
            return StatusCode(500, new { message = "An error occurred while retrieving vehicles" });
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<Vehicle>> GetVehicleById(int id)
    {
        try
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle not found" });
            }

            return Ok(vehicle);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving vehicle");
            return StatusCode(500, new { message = "An error occurred while retrieving the vehicle" });
        }
    }
}

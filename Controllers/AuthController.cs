using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarDealershipAPI.Data;
using CarDealershipAPI.Models;
using CarDealershipAPI.DTOs;
using CarDealershipAPI.Services;

namespace CarDealershipAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;
    private readonly OTPService _otpService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, JwtService jwtService, OTPService otpService, ILogger<AuthController> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _otpService = otpService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email already exists" });
            }

            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest(new { message = "Username already exists" });
            }

            var otpCode = await _otpService.GenerateOTP(request.Email, "Register");

            return Ok(new { 
                message = "OTP sent successfully. Please verify to complete registration.",
                email = request.Email,
                purpose = "Register",
                note = "Check console for OTP code (simulated delivery)"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, new { message = "An error occurred during registration" });
        }
    }

    [HttpPost("register/verify")]
    public async Task<ActionResult<AuthResponse>> VerifyRegistration([FromBody] VerifyRegistrationRequest request)
    {
        try
        {
            if (!await _otpService.ValidateOTP(request.Email, request.OTPCode, "Register"))
            {
                return BadRequest(new { message = "Invalid or expired OTP" });
            }

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email already exists" });
            }

            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest(new { message = "Username already exists" });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = request.Role == "Admin" ? "Admin" : "Customer",
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                Message = "Registration successful"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying registration");
            return StatusCode(500, new { message = "An error occurred during registration verification" });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var otpCode = await _otpService.GenerateOTP(user.Email, "Login");

            return Ok(new { 
                message = "OTP sent successfully. Please verify to complete login.",
                email = user.Email,
                purpose = "Login",
                note = "Check console for OTP code (simulated delivery)"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [HttpPost("login/verify")]
    public async Task<ActionResult<AuthResponse>> VerifyLogin([FromBody] VerifyOTPRequest otpRequest)
    {
        try
        {
            if (!await _otpService.ValidateOTP(otpRequest.Identifier, otpRequest.OTPCode, "Login"))
            {
                return BadRequest(new { message = "Invalid or expired OTP" });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == otpRequest.Identifier);

            if (user == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                Message = "Login successful"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying login");
            return StatusCode(500, new { message = "An error occurred during login verification" });
        }
    }
}

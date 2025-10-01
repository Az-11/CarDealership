using CarDealershipAPI.Data;
using CarDealershipAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CarDealershipAPI.Services;

public class OTPService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OTPService> _logger;

    public OTPService(AppDbContext context, ILogger<OTPService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string> GenerateOTP(string identifier, string purpose)
    {
        var code = new Random().Next(100000, 999999).ToString();
        
        var otp = new OTP
        {
            Identifier = identifier,
            Code = code,
            Purpose = purpose,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false
        };

        _context.OTPs.Add(otp);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"[OTP] Generated OTP for {identifier} ({purpose}): {code}");
        Console.WriteLine($"\n========== OTP CODE ==========");
        Console.WriteLine($"Identifier: {identifier}");
        Console.WriteLine($"Purpose: {purpose}");
        Console.WriteLine($"Code: {code}");
        Console.WriteLine($"Expires: {otp.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC");
        Console.WriteLine($"==============================\n");

        return code;
    }

    public async Task<bool> ValidateOTP(string identifier, string code, string purpose)
    {
        var otp = await _context.OTPs
            .Where(o => o.Identifier == identifier && 
                       o.Code == code && 
                       o.Purpose == purpose && 
                       !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp == null)
        {
            _logger.LogWarning($"[OTP] Invalid OTP attempt for {identifier} ({purpose})");
            return false;
        }

        if (DateTime.UtcNow > otp.ExpiresAt)
        {
            _logger.LogWarning($"[OTP] Expired OTP attempt for {identifier} ({purpose})");
            return false;
        }

        otp.IsUsed = true;
        await _context.SaveChangesAsync();

        _logger.LogInformation($"[OTP] Successfully validated OTP for {identifier} ({purpose})");
        return true;
    }

    public async Task CleanupExpiredOTPs()
    {
        var expiredOTPs = await _context.OTPs
            .Where(o => DateTime.UtcNow > o.ExpiresAt || o.IsUsed)
            .ToListAsync();

        _context.OTPs.RemoveRange(expiredOTPs);
        await _context.SaveChangesAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using CarDealershipAPI.Models;

namespace CarDealershipAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<OTP> OTPs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.VIN).IsUnique();
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Vehicle).WithMany().HasForeignKey(e => e.VehicleId);
            entity.HasOne(e => e.Customer).WithMany(u => u.Purchases).HasForeignKey(e => e.CustomerId);
        });

        modelBuilder.Entity<OTP>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@dealership.com",
                PasswordHash = adminPasswordHash,
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        );

        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle { Id = 1, Make = "Toyota", Model = "Camry", Year = 2023, Price = 28500, Color = "Silver", VIN = "1HGBH41JXMN109186", Mileage = 5000, Status = "Available" },
            new Vehicle { Id = 2, Make = "Honda", Model = "Civic", Year = 2024, Price = 25000, Color = "Blue", VIN = "2HGBH41JXMN109187", Mileage = 1000, Status = "Available" },
            new Vehicle { Id = 3, Make = "Ford", Model = "F-150", Year = 2023, Price = 42000, Color = "Black", VIN = "3HGBH41JXMN109188", Mileage = 8000, Status = "Available" },
            new Vehicle { Id = 4, Make = "Chevrolet", Model = "Malibu", Year = 2023, Price = 27000, Color = "White", VIN = "4HGBH41JXMN109189", Mileage = 6500, Status = "Available" },
            new Vehicle { Id = 5, Make = "Tesla", Model = "Model 3", Year = 2024, Price = 45000, Color = "Red", VIN = "5HGBH41JXMN109190", Mileage = 500, Status = "Available" },
            new Vehicle { Id = 6, Make = "BMW", Model = "X5", Year = 2023, Price = 62000, Color = "Gray", VIN = "6HGBH41JXMN109191", Mileage = 12000, Status = "Available" },
            new Vehicle { Id = 7, Make = "Mercedes", Model = "C-Class", Year = 2024, Price = 48000, Color = "Black", VIN = "7HGBH41JXMN109192", Mileage = 2000, Status = "Available" },
            new Vehicle { Id = 8, Make = "Audi", Model = "A4", Year = 2023, Price = 43000, Color = "Silver", VIN = "8HGBH41JXMN109193", Mileage = 7500, Status = "Available" },
            new Vehicle { Id = 9, Make = "Nissan", Model = "Altima", Year = 2023, Price = 26000, Color = "Blue", VIN = "9HGBH41JXMN109194", Mileage = 9000, Status = "Available" },
            new Vehicle { Id = 10, Make = "Hyundai", Model = "Sonata", Year = 2024, Price = 29000, Color = "White", VIN = "AHGBH41JXMN109195", Mileage = 3000, Status = "Available" },
            new Vehicle { Id = 11, Make = "Mazda", Model = "CX-5", Year = 2023, Price = 32000, Color = "Red", VIN = "BHGBH41JXMN109196", Mileage = 4500, Status = "Available" },
            new Vehicle { Id = 12, Make = "Volkswagen", Model = "Passat", Year = 2023, Price = 30000, Color = "Gray", VIN = "CHGBH41JXMN109197", Mileage = 5500, Status = "Available" }
        );
    }
}

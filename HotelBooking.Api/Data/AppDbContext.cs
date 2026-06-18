using HotelBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HotelBooking.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // ── User ───────────────────────────────────────────
        model.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.Role).HasMaxLength(50).IsRequired();
        });

        // ── RoomType ──────────────────────────────────────
        model.Entity<RoomType>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasMany(x => x.Rooms).WithOne(x => x.RoomType).HasForeignKey(x => x.RoomTypeId);
        });

        // ── Room ──────────────────────────────────────────
        model.Entity<Room>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.RoomNumber).HasMaxLength(10).IsRequired();
            e.Property(x => x.PricePerNight).HasPrecision(10, 2);
            e.Property(x => x.Status).HasConversion<string>();

            e.Property(x => x.Amenities)
             .HasConversion(
                 v => string.Join("|", v),
                 v => v.Split("|", StringSplitOptions.RemoveEmptyEntries).ToList()
             );
        });

        // ── Guest ─────────────────────────────────────────
        model.Entity<Guest>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.AuthUserId).IsUnique();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        });

        // ── Reservation ───────────────────────────────────
        model.Entity<Reservation>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.RoomId, x.CheckInDate, x.CheckOutDate });
            e.Property(x => x.TotalPrice).HasPrecision(10, 2);
            e.Property(x => x.Status).HasConversion<string>();
            e.Ignore(x => x.Nights);

            e.Property(x => x.RowVersion)
            .HasDefaultValue(0u)
            .IsConcurrencyToken();

            e.HasOne(x => x.Room)
             .WithMany(x => x.Reservations)
             .HasForeignKey(x => x.RoomId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Guest)
             .WithMany(x => x.Reservations)
             .HasForeignKey(x => x.GuestId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Seed data ─────────────────────────────────────
        SeedData(model);
    }

    private static void SeedData(ModelBuilder model)
    {
        // Seed users with hashed passwords
        var adminId = new Guid("11111111-0000-0000-0000-000000000011");
        var staffId = new Guid("11111111-0000-0000-0000-000000000012");

        model.Entity<User>().HasData(
            new User
            {
                Id = adminId,
                Username = "admin",
                Email = "admin@hotelease.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = staffId,
                Username = "staff",
                Email = "staff@hotelease.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),
                Role = "staff",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        model.Entity<Guest>().HasData(
            new Guest
            {
                Id = new Guid("11111111-0000-0000-0000-000000000021"),
                AuthUserId = staffId,
                FullName = "John Doe",
                Email = "staff@email.com",
                Nationality = "American",
                Phone = "+1-555-1234",
                IcOrPassport = "A12345678"
            },
            new Guest
            {
                Id = new Guid("11111111-0000-0000-0000-000000000022"),
                AuthUserId = adminId,
                FullName = "John Admin",
                Email = "staff2@email.com",
                Nationality = "American",
                Phone = "+1-555-5678",
                IcOrPassport = "A87654321"
            }
        );

        var standardId = new Guid("11111111-0000-0000-0000-000000000001");
        var deluxeId = new Guid("11111111-0000-0000-0000-000000000002");
        var suiteId = new Guid("11111111-0000-0000-0000-000000000003");

        model.Entity<RoomType>().HasData(
            new RoomType { Id = standardId, Name = "Standard", Description = "Comfortable room with essential amenities.", Capacity = 2, MaxAdults = 2 },
            new RoomType { Id = deluxeId, Name = "Deluxe", Description = "Spacious room with premium furnishings and city view.", Capacity = 2, MaxAdults = 3 },
            new RoomType { Id = suiteId, Name = "Suite", Description = "Luxurious suite with separate living area and panoramic view.", Capacity = 4, MaxAdults = 4 }
        );

        model.Entity<Room>().HasData(
            new Room { Id = Guid.NewGuid(), RoomNumber = "101", RoomTypeId = standardId, PricePerNight = 280, Floor = 1, Status = RoomStatus.Available, Amenities = ["WiFi", "Air Conditioning", "TV"] },
            new Room { Id = Guid.NewGuid(), RoomNumber = "102", RoomTypeId = standardId, PricePerNight = 280, Floor = 1, Status = RoomStatus.Available, Amenities = ["WiFi", "Air Conditioning", "TV"] },
            new Room { Id = Guid.NewGuid(), RoomNumber = "201", RoomTypeId = deluxeId, PricePerNight = 450, Floor = 2, Status = RoomStatus.Available, Amenities = ["WiFi", "Air Conditioning", "TV", "Mini Bar", "City View"] },
            new Room { Id = Guid.NewGuid(), RoomNumber = "202", RoomTypeId = deluxeId, PricePerNight = 450, Floor = 2, Status = RoomStatus.Available, Amenities = ["WiFi", "Air Conditioning", "TV", "Mini Bar", "City View"] },
            new Room { Id = Guid.NewGuid(), RoomNumber = "301", RoomTypeId = suiteId, PricePerNight = 880, Floor = 3, Status = RoomStatus.Available, Amenities = ["WiFi", "Air Conditioning", "TV", "Mini Bar", "Jacuzzi", "Panoramic View", "Living Room"] }
        );
    }
}
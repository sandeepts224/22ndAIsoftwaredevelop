using Microsoft.EntityFrameworkCore;
using NavyAssetManager.Api.Models;

namespace NavyAssetManager.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<User> Users => Set<User>();
    public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.Location)
            .WithMany(l => l.Assets)
            .HasForeignKey(a => a.LocationId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.AssignedUser)
            .WithMany(u => u.AssignedAssets)
            .HasForeignKey(a => a.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<StatusHistory>()
            .HasOne(sh => sh.Asset)
            .WithMany(a => a.StatusHistories)
            .HasForeignKey(sh => sh.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Asset>()
            .HasIndex(a => a.SerialNumber)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Main Warehouse", Building = "Building A", Room = "101" },
            new Location { Id = 2, Name = "Communications Center", Building = "Building B", Room = "201" },
            new Location { Id = 3, Name = "Engine Room", Building = "Ship Deck 1", Room = "ER-1" },
            new Location { Id = 4, Name = "Bridge", Building = "Ship Deck 3", Room = "Bridge" },
            new Location { Id = 5, Name = "Armory", Building = "Building C", Room = "Secure-1" },
            new Location { Id = 6, Name = "Medical Bay", Building = "Building D", Room = "Med-1" },
            new Location { Id = 7, Name = "IT Center", Building = "Building A", Room = "102" },
            new Location { Id = 8, Name = "Training Facility", Building = "Building E", Room = "T-100" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "jsmith", Password = "hashed_password", Email = "jsmith@navy.mil", FullName = "John Smith", Department = "Operations" },
            new User { Id = 2, Username = "mjohnson", Password = "hashed_password", Email = "mjohnson@navy.mil", FullName = "Mary Johnson", Department = "Communications" },
            new User { Id = 3, Username = "rwilliams", Password = "hashed_password", Email = "rwilliams@navy.mil", FullName = "Robert Williams", Department = "Engineering" },
            new User { Id = 4, Username = "admin", Password = "hashed_password", Email = "admin@navy.mil", FullName = "System Admin", Department = "IT" },
            new User { Id = 5, Username = "kbrown", Password = "hashed_password", Email = "kbrown@navy.mil", FullName = "Karen Brown", Department = "Medical" }
        );

        modelBuilder.Entity<Asset>().HasData(
            new Asset { Id = 1, Name = "AN/PRC-152 Radio", SerialNumber = "RAD-001-2024", Status = "Operational", LocationId = 2, AssignedUserId = 2, Category = "Communications", Description = "Handheld multiband radio" },
            new Asset { Id = 2, Name = "AN/PRC-152 Radio", SerialNumber = "RAD-002-2024", Status = "Operational", LocationId = 2, AssignedUserId = 2, Category = "Communications", Description = "Handheld multiband radio" },
            new Asset { Id = 3, Name = "Navigation Computer", SerialNumber = "NAV-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 1, Category = "Navigation", Description = "Primary navigation system" },
            new Asset { Id = 4, Name = "Diesel Generator", SerialNumber = "GEN-001-2024", Status = "Under Maintenance", LocationId = 3, AssignedUserId = 3, Category = "Power", Description = "Emergency backup generator" },
            new Asset { Id = 5, Name = "Radar System AN/SPS-49", SerialNumber = "RDR-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 1, Category = "Detection", Description = "Long-range air search radar" },
            new Asset { Id = 6, Name = "Fire Control Computer", SerialNumber = "FCC-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 1, Category = "Weapons", Description = "Fire control targeting system" },
            new Asset { Id = 7, Name = "Night Vision Goggles", SerialNumber = "NVG-001-2024", Status = "Operational", LocationId = 5, AssignedUserId = null, Category = "Optics", Description = "AN/PVS-14 monocular NVG" },
            new Asset { Id = 8, Name = "Night Vision Goggles", SerialNumber = "NVG-002-2024", Status = "Operational", LocationId = 5, AssignedUserId = null, Category = "Optics", Description = "AN/PVS-14 monocular NVG" },
            new Asset { Id = 9, Name = "Night Vision Goggles", SerialNumber = "NVG-003-2024", Status = "Under Maintenance", LocationId = 1, AssignedUserId = null, Category = "Optics", Description = "AN/PVS-14 monocular NVG - Lens repair" },
            new Asset { Id = 10, Name = "Medical Defibrillator", SerialNumber = "MED-001-2024", Status = "Operational", LocationId = 6, AssignedUserId = 5, Category = "Medical", Description = "Automated external defibrillator" },
            new Asset { Id = 11, Name = "Laptop - Toughbook", SerialNumber = "LPT-001-2024", Status = "Operational", LocationId = 7, AssignedUserId = 4, Category = "IT", Description = "Panasonic Toughbook CF-33" },
            new Asset { Id = 12, Name = "Laptop - Toughbook", SerialNumber = "LPT-002-2024", Status = "Operational", LocationId = 7, AssignedUserId = 4, Category = "IT", Description = "Panasonic Toughbook CF-33" },
            new Asset { Id = 13, Name = "Satellite Phone", SerialNumber = "SAT-001-2024", Status = "Operational", LocationId = 2, AssignedUserId = 2, Category = "Communications", Description = "Iridium 9575 Extreme" },
            new Asset { Id = 14, Name = "Thermal Imaging Camera", SerialNumber = "TIC-001-2024", Status = "Operational", LocationId = 5, AssignedUserId = null, Category = "Optics", Description = "FLIR Scout III" },
            new Asset { Id = 15, Name = "Portable Sonar Unit", SerialNumber = "SNR-001-2024", Status = "Under Maintenance", LocationId = 1, AssignedUserId = 3, Category = "Detection", Description = "AN/SQS-56 sonar system" },
            new Asset { Id = 16, Name = "GPS Receiver", SerialNumber = "GPS-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 1, Category = "Navigation", Description = "Military-grade GPS unit" },
            new Asset { Id = 17, Name = "GPS Receiver", SerialNumber = "GPS-002-2024", Status = "Operational", LocationId = 8, AssignedUserId = null, Category = "Navigation", Description = "Military-grade GPS unit" },
            new Asset { Id = 18, Name = "Binoculars - Marine", SerialNumber = "BIN-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 1, Category = "Optics", Description = "Steiner 7x50 Marine binoculars" },
            new Asset { Id = 19, Name = "Life Raft", SerialNumber = "LFR-001-2024", Status = "Operational", LocationId = 1, AssignedUserId = null, Category = "Safety", Description = "25-person inflatable life raft" },
            new Asset { Id = 20, Name = "Life Raft", SerialNumber = "LFR-002-2024", Status = "Decommissioned", LocationId = 1, AssignedUserId = null, Category = "Safety", Description = "25-person inflatable life raft - Expired certification" },
            new Asset { Id = 21, Name = "Welding Equipment", SerialNumber = "WLD-001-2024", Status = "Operational", LocationId = 3, AssignedUserId = 3, Category = "Maintenance", Description = "Miller TIG welder" },
            new Asset { Id = 22, Name = "Compressor Unit", SerialNumber = "CMP-001-2024", Status = "Operational", LocationId = 3, AssignedUserId = 3, Category = "Maintenance", Description = "Industrial air compressor" },
            new Asset { Id = 23, Name = "Water Purification System", SerialNumber = "WPS-001-2024", Status = "Operational", LocationId = 3, AssignedUserId = 3, Category = "Life Support", Description = "Reverse osmosis water purifier" },
            new Asset { Id = 24, Name = "Portable Generator", SerialNumber = "PGN-001-2024", Status = "Decommissioned", LocationId = 1, AssignedUserId = null, Category = "Power", Description = "5kW portable generator - Motor failure" },
            new Asset { Id = 25, Name = "Signal Lamp", SerialNumber = "SGL-001-2024", Status = "Operational", LocationId = 4, AssignedUserId = 2, Category = "Communications", Description = "Aldis signal lamp" }
        );
    }
}

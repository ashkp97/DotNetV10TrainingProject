using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShopSearch.Models;

public class ProductDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductA> Products { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<AppUserRole> AppUserRoles { get; set; }

    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //indexes
        modelBuilder.Entity<ProductA>()
        .HasIndex(p => p.Title)
        .HasDatabaseName("IX_Products_Title");

        modelBuilder.Entity<ProductA>()
        .HasIndex(p => p.CategoryId)
        .HasDatabaseName("IX_Products_CategoryId");

        modelBuilder.Entity<ProductA>()
        .HasIndex(p => new { p.IsActive, p.CreatedAtUtc })
        .HasDatabaseName("IX_Products_IsActive_CreatedAtUtc");

        
        // Composite key for AppUserRole
        modelBuilder.Entity<AppUserRole>()
            .HasKey(ur => new { ur.AppUserId, ur.RoleId });

        // Relationships
        modelBuilder.Entity<AppUserRole>()
            .HasOne(ur => ur.AppUser)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.AppUserId);

        modelBuilder.Entity<AppUserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Books" },
            new Category { Id = 3, Name = "Home" }
        );

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Buyer" }
        );

        // Seed Users (hashed/salted passwords)
        var adminId = new Guid("11111111-1111-1111-1111-111111111111");
        var buyerId = new Guid("22222222-2222-2222-2222-222222222222");
        var createdAt = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = adminId,
                Username = "admin",
                PasswordHash = new byte[] {162,59,72,217,17,233,140,160,13,57,199,181,149,173,158,214,58,160,113,31,143,220,46,132,94,110,108,71,193,154,15,225},
                PasswordSalt = new byte[] { 94, 104, 98, 3, 58, 156, 29, 175, 224, 159, 116, 140, 147, 21, 106, 88 },
                IsActive = true
            },
            new AppUser
            {
                Id = buyerId,
                Username = "buyer",
                PasswordHash = new byte[] {68,202,75,5,185,236,52,251,199,124,115,110,249,228,141,238,130,173,169,37,115,219,149,64,245,95,153,157,177,119,20,252},
                PasswordSalt = new byte[] {158,144,231,228,179,44,133,212,136,76,134,89,60,151,92,54},
                IsActive = true
            }
        );

        modelBuilder.Entity<AppUserRole>().HasData(
            new AppUserRole { AppUserId = adminId, RoleId = 1 },
            new AppUserRole { AppUserId = buyerId, RoleId = 2 }
        );

        modelBuilder.Entity<ProductA>().HasData(
            new ProductA { Id = 1, Sku = "ELEC001", Title = "Smartphone", Description = "Mobile phone", Price = 699, CategoryId = 1, IsActive = true, CreatedAtUtc = createdAt },
            new ProductA { Id = 2, Sku = "BOOK001", Title = "C# in Depth", Description = "Knowledge artivles", Price = 49, CategoryId = 2, IsActive = true, CreatedAtUtc = createdAt },
            new ProductA { Id = 3, Sku = "HOME001", Title = "Vacuum Cleaner", Description = "house hold wquipments", Price = 129, CategoryId = 3, IsActive = true, CreatedAtUtc = createdAt }
        );
    }
}
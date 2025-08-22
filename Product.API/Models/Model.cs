using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSearch.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;
    }

    public class ProductA
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(40)]
        public string Sku { get; set; } = default!;

        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // FK
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }

    public class AppUser
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string Username { get; set; } = default!;

        // Store hashed credentials; do NOT store raw passwords.
        [Required]
        public byte[] PasswordHash { get; set; } = default!;

        [Required]
        public byte[] PasswordSalt { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    }

    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = default!; // e.g., "Admin", "Buyer"

        public ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    }

    public class AppUserRole
    {
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }
    }
}
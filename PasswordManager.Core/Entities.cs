using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PasswordManager.Core;

public enum VaultRole
{
    Owner,
    Editor,
    ReadOnly
}

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string MasterPasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<VaultMember> VaultMemberships { get; set; } = new List<VaultMember>();
}

public class Vault
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<VaultMember> Members { get; set; } = new List<VaultMember>();
    public ICollection<VaultItem> Items { get; set; } = new List<VaultItem>();
}

public class VaultMember
{
    public Guid VaultId { get; set; }
    public Vault Vault { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public VaultRole Role { get; set; } = VaultRole.ReadOnly;
}

public class VaultItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VaultId { get; set; }
    public Vault Vault { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    public string? AppUrl { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    [Required]
    public string EncryptedPassword { get; set; } = string.Empty;
    public string? FaviconUrl { get; set; }
    public bool IsCompromised { get; set; } = false;

    // Natywne wsparcie dla JSONB w PostgreSQL (np. klucze SSH, PIN-y, notatki)
    [Column(TypeName = "jsonb")]
    public string? CustomFieldsJson { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PasswordHistory> History { get; set; } = new List<PasswordHistory>();
    public ICollection<ItemTag> ItemTags { get; set; } = new List<ItemTag>();
}

public class PasswordHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VaultItemId { get; set; }
    public VaultItem VaultItem { get; set; } = null!;

    [Required]
    public string OldEncryptedPassword { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<ItemTag> ItemTags { get; set; } = new List<ItemTag>();
}

public class ItemTag
{
    public Guid VaultItemId { get; set; }
    public VaultItem VaultItem { get; set; } = null!;

    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}

public class SecurityAuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UserId { get; set; }
    public Guid? VaultItemId { get; set; }
    [Required, MaxLength(100)]
    public string Action { get; set; } = string.Empty; // np. "PASSWORD_ROTATED", "ITEM_VIEWED"
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

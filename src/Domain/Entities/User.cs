using HomeChef.Domain.Common;
using HomeChef.Domain.Enums;

namespace HomeChef.Domain.Entities;

public class User : AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Demo only. For production use ASP.NET Core Identity (recommended).
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public Chef? ChefProfile { get; set; }
}

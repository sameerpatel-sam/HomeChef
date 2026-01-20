using HomeChef.Domain.Common;

namespace HomeChef.Domain.Entities;

public class MenuItem : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid ChefId { get; set; }
    public Chef Chef { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
}

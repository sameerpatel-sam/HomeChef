using HomeChef.Domain.Common;

namespace HomeChef.Domain.Entities;

public class CartItem : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public Guid MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; } = 1;
}

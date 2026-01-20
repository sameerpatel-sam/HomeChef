using HomeChef.Domain.Common;

namespace HomeChef.Domain.Entities;

public class Cart : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public Guid ChefId { get; set; }

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

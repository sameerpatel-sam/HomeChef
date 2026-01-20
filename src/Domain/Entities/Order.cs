using HomeChef.Domain.Common;
using HomeChef.Domain.Enums;

namespace HomeChef.Domain.Entities;

public class Order : AuditableEntity, ISoftDeletable
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    public Guid ChefId { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.PLACED;

    public decimal TotalAmount { get; set; }

    public bool IsDeleted { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}

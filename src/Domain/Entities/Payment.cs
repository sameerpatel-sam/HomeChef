using HomeChef.Domain.Common;
using HomeChef.Domain.Enums;

namespace HomeChef.Domain.Entities;

public class Payment : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.PENDING;

    public string TransactionRef { get; set; } = string.Empty;
}

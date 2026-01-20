using HomeChef.Domain.Common;

namespace HomeChef.Domain.Entities;

public class Chef : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsOnline { get; set; }

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

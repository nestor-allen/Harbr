namespace Harbr.Domain.Entities;

public abstract class TenantEntityProps
{
  public Guid Id { get; set; }
  public Guid TenantId { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
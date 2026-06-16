namespace Harbr.Domain.Entities;
public class Tenant
{
  public Guid Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Subdomain { get; set; } = string.Empty;
  public bool IsActive { get; set; } = true;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

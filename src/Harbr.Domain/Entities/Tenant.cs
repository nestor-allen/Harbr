namespace Harbr.Domain.Entities;
public class Tenant
{
  public Guid Id { get; set; }
  public string Name { get; set; }
  public string Subdomain { get; set; }
  public bool IsActive { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
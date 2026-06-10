namespace Harbr.Domain.Entities;

public class Project : TenantEntityProps
{
  public string Name { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public DateTime? DeletedAt { get; set; }
  public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}
using Harbr.Domain.Enums;
namespace Harbr.Domain.Entities;

public class ProjectTask : TenantEntityProps
{
  public Guid ProjectId { get; set; }
  public Project Project { get; set; } = null!;
  public string Title { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public string? AssignedTo { get; set; }
  public TaskPriority Priority { get; set; } = TaskPriority.Low;
  public StatusOnTask Status { get; set; } = StatusOnTask.ToDo;
  public DateTime? DueDate { get; set; }
  public bool IsCompleted { get; set; }
  public DateTime? DeletedAt { get; set; }
}
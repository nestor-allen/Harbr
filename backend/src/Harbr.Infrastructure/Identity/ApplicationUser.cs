using Microsoft.AspNetCore.Identity;
using Harbr.Domain.Enums;

namespace Harbr.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
  public Guid TenantId { get; set; }
  public string FullName { get; set; } = string.Empty;
  public UserRole Role { get; set; } = UserRole.Member;
}

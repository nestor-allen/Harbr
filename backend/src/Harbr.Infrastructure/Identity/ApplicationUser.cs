using Microsoft.AspNetCore.Identity;
using Harbr.Domain.Enums;

namespace Harbr.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
  public Guid TenantId { get; set; }
  public string FirstName { get; set; } = string.Empty;
  public string LastName { get; set; } = string.Empty;
  public UserRole Role { get; set; } = UserRole.Member;
  public string FullName =>
      string.IsNullOrWhiteSpace($"{FirstName}{LastName}")
          ? Email ?? string.Empty
          : $"{FirstName} {LastName}".Trim();
}

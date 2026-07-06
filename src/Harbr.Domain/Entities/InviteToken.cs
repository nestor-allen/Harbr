namespace Harbr.Domain.Entities;

public class InviteToken
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set;}
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
}
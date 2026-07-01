namespace Harbr.Application.Common.Interfaces;

public interface IEmailInviteService
{
  Task SendInvite(string email);
}

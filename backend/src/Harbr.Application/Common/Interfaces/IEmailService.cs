namespace Harbr.Application.Common.Interfaces;

public interface IEmailService
{
  Task SendInvite(string email, string token);

  Task SendResetPassword(string email, string token);
}

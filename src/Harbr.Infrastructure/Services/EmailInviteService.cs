using Harbr.Application.Common.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Options;
using Harbr.Infrastructure.Persistence.Configurations;

namespace Harbr.Infrastructure.Services;

public class EmailInviteService : IEmailInviteService 
{
  private readonly ExternalApiOptions _options;

  public EmailInviteService(IOptions<ExternalApiOptions> options)
  {
    _options = options.Value;
  }

  public async Task SendInvite(string email)
  {
    var key = _options.ApiKey;
    var client = new SendGridClient(key);
  
    var from = new EmailAddress(_options.FromEmail, _options.FromName);
    var subject = "You have been invited to join Harbr";
    var plainTextContent = $"You have been invited to join a workspace on Harbr. Click the link below to accept your invitation: {{INVITE_LINK}}";
    var htmlContent = $"<p>You have been invited to join a workspace on Harbr.</p><p>Click <a href='{{INVITE_LINK}}'>here</a> to accept your invitation.</p>";
    var to = new EmailAddress(email);
    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent,htmlContent);
    var response = await client.SendEmailAsync(msg);
    
    if (!response.IsSuccessStatusCode)
    {
        throw new InvalidOperationException($"Failed to send invite email. Status: {response.StatusCode}");
    }
  }
}

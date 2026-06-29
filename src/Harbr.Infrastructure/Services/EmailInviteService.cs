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
    var subject = "You are Invited to Join ...";
    var to = new EmailAddress(email);
    var plainTextContent = "We would like you to have you on ... team! Here is your invite: {LINK HERE}";
    var htmlContent = $"<p>{plainTextContent}</p>";
    
    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent,htmlContent);
    var response = await client.SendEmailAsync(msg);
    
    if (!response.IsSuccessStatusCode)
    {
        throw new Exception($"Failed to send email. Status Code: {response.StatusCode}");
    }
  }
}

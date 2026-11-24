using Harbr.Application.Common.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Harbr.Infrastructure.Persistence.Configurations;

namespace Harbr.Infrastructure.Services;

public class EmailService : IEmailService
{
  private readonly ExternalApiOptions _options;
  private readonly string _frontendUrl;

  public EmailService(IOptions<ExternalApiOptions> options, IConfiguration config)
  {
    _options = options.Value;
    _frontendUrl = (config["App:FrontendUrl"] ?? "http://localhost:5173").TrimEnd('/');
  }

  public async Task SendInvite(string email, string token)
  {
    var client = new SendGridClient(_options.ApiKey);
    var from = new EmailAddress(_options.FromEmail, _options.FromName);
    var subject = "You have been invited to join Harbr";
    var to = new EmailAddress(email);

    var inviteLink = $"{_frontendUrl}/accept-invite?token={Uri.EscapeDataString(token)}";

    var plainTextContent = $"You have been invited to join a workspace on Harbr. Click the link below to accept your invitation: {inviteLink}";
    var htmlContent = $"<p>You have been invited to join a workspace on Harbr.</p><p>Click <a href='{inviteLink}'>here</a> to accept your invitation.</p><p>This link expires in 48 hours.</p>";

    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
    var response = await client.SendEmailAsync(msg);

    if (!response.IsSuccessStatusCode)
        throw new InvalidOperationException($"Failed to send invite email. Status: {response.StatusCode}");
  }

  public async Task SendResetPassword(string email, string token)
  {
    var client = new SendGridClient(_options.ApiKey);
    var from = new EmailAddress(_options.FromEmail, _options.FromName);
    var subject = "Reset Password for Harbr.";
    var to = new EmailAddress(email);

    var resetPasswordLink = $"{_frontendUrl}/reset-password?token={Uri.EscapeDataString(token)}";

    var plainTextContent = $"You have received a reset password link to reset your password. Click the link to reset it: {resetPasswordLink}";
    var htmlContent = $"<p> You have received a reset password link to reset your password for Harbr. </p><p>Click <a href='{resetPasswordLink}'>here</a> to reset it.</p><p>This link expires in 48 hours.</p>";

    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
    var response = await client.SendEmailAsync(msg);

    if (!response.IsSuccessStatusCode)
        throw new InvalidOperationException($"Failed to send reset password. Status: {response.StatusCode}");
  }
}
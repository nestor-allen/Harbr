using System.Net.Http.Json;
using Harbr.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Harbr.Infrastructure.Services;

public class ResendEmailService : IEmailService
{
    private readonly HttpClient _http;
    private readonly ResendOptions _options;
    private readonly string _frontendUrl;

    public ResendEmailService(
        HttpClient http,
        IOptions<ResendOptions> options,
        IConfiguration config)
    {
        _http = http;
        _options = options.Value;
        _frontendUrl = (config["App:FrontendUrl"] ?? "http://localhost:5173").TrimEnd('/');
    }

    public Task SendInvite(string email, string token)
    {
        var link = $"{_frontendUrl}/accept-invite?token={Uri.EscapeDataString(token)}";

        return SendAsync(
            email,
            "You have been invited to join Harbr",
            $"You have been invited to join a workspace on Harbr. Accept your invitation: {link}",
            $"<p>You have been invited to join a workspace on Harbr.</p>" +
            $"<p>Click <a href=\"{link}\">here</a> to accept your invitation.</p>" +
            $"<p>This link expires in 48 hours.</p>");
    }

    public Task SendResetPassword(string email, string token)
    {
        var link = $"{_frontendUrl}/reset-password?token={Uri.EscapeDataString(token)}";

        return SendAsync(
            email,
            "Reset your Harbr password",
            $"Reset your password: {link} (expires in 1 hour)",
            $"<p>We received a request to reset your Harbr password.</p>" +
            $"<p>Click <a href=\"{link}\">here</a> to choose a new one.</p>" +
            $"<p>This link expires in 1 hour. If you didn't ask for this, ignore this email.</p>");
    }

    private async Task SendAsync(string to, string subject, string text, string html)
    {
        var body = new
        {
            from = $"{_options.FromName} <{_options.FromEmail}>",
            to = new[] { to },
            subject,
            text,
            html
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails")
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiKey);

        using var response = await _http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to send email. Status: {(int)response.StatusCode}. {detail}");
        }
    }
}
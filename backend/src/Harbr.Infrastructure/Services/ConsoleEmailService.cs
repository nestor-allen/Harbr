using Harbr.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Harbr.Infrastructure.Services;

public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;
    private readonly string _frontendUrl;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger, IConfiguration config)
    {
        _logger = logger;
        _frontendUrl = (config["App:FrontendUrl"] ?? "http://localhost:5173").TrimEnd('/');
    }

    public Task SendInvite(string email, string token)
    {
        _logger.LogInformation("INVITE for {Email}: {Link}", email,
            $"{_frontendUrl}/accept-invite?token={Uri.EscapeDataString(token)}");
        return Task.CompletedTask;
    }

    public Task SendResetPassword(string email, string token)
    {
        _logger.LogInformation("PASSWORD RESET for {Email}: {Link}", email,
            $"{_frontendUrl}/reset-password?token={Uri.EscapeDataString(token)}");
        return Task.CompletedTask;
    }
}

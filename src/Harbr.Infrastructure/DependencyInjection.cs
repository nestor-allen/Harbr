using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Harbr.Infrastructure.Persistence.Configurations;
using Harbr.Application.Common.Interfaces;
using Harbr.Infrastructure.Services;

namespace Harbr.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    services.Configure<ExternalApiOptions>(configuration.GetSection(ExternalApiOptions.SectionName));

    services.AddScoped<IEmailInviteService, EmailInviteService>();

    return services;
  }
}

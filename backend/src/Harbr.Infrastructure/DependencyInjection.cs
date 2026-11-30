using Harbr.Application.Common.Interfaces;
using Harbr.Infrastructure.Identity;
using Harbr.Infrastructure.MultiTenancy;
using Harbr.Infrastructure.Persistence;
using Harbr.Infrastructure.Persistence.Configurations;
using Harbr.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace Harbr.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAppDbContext>(provider =>
            provider.GetRequiredService<AppDbContext>());

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // Multi-tenancy
        services.AddScoped<TenantService>();
        services.AddScoped<ITenantService>(provider =>
            provider.GetRequiredService<TenantService>());

        // Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITokenService, TokenService>();

        // SendGrid
        services.Configure<ExternalApiOptions>(
            configuration.GetSection(ExternalApiOptions.SectionName));
        if (environment.IsDevelopment())
            services.AddScoped<IEmailService, ConsoleEmailService>();
        else
            services.AddScoped<IEmailService, EmailService>();


        // Redis
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
        });

        return services;
    }
}
using Harbr.Application.Common.Interfaces;
using Harbr.Infrastructure.Identity;
using Harbr.Infrastructure.MultiTenancy;
using Harbr.Infrastructure.Persistence;
using Harbr.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Harbr.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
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

                // Email
        services.Configure<ResendOptions>(
            configuration.GetSection(ResendOptions.SectionName));

        if (configuration["Email:Provider"] == "Resend")
            services.AddHttpClient<IEmailService, ResendEmailService>();
        else
            services.AddScoped<IEmailService, ConsoleEmailService>();


        // Redis
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
        });

        return services;
    }
}
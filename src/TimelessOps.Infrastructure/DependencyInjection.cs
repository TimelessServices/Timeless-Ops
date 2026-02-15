using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TimelessOps.Application.Interfaces;
using TimelessOps.Infrastructure.Services;
using TimelessOps.Domain.Identity;
using TimelessOps.Infrastructure.Persistence;

namespace TimelessOps.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connStr = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connStr))
            throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection");

        services.AddDbContext<TimelessOpsDbContext>(options =>
        {
            options.UseSqlServer(connStr);
        });

        // ASP.NET Identity (cookie auth by default; works fine for API + Swagger too)
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // keep dev-friendly defaults; tighten later
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<TimelessOpsDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IServiceInstanceService, ServiceInstanceService>();

        // Infrastructure services later:
        // services.AddScoped<IAssetStorage, S3AssetStorage>();

        return services;
    }
}
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace TimelessOps.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // AutoMapper scans this assembly for Profiles
        services.AddAutoMapper(cfg => { }, typeof(DependencyInjection).Assembly);

        // FluentValidation scans this assembly for validators (optional; safe)
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);

        return services;
    }
}
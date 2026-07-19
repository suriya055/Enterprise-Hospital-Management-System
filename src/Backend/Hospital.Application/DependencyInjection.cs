using FluentValidation;
using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Services;
using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Authorization.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        services.Configure<AuthenticationOptions>(configuration.GetSection(AuthenticationOptions.SectionName));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);

        // Authentication Services
        services.AddScoped<IPasswordPolicyService, PasswordPolicyService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        // Authorization Services (Phase 04)
        services.AddSingleton<IPermissionCache, PermissionCache>();
        services.AddScoped<IPermissionResolver, PermissionResolver>();
        services.AddScoped<IClaimsBuilder, ClaimsBuilder>();
        services.AddScoped<AuthorizationService>();
        services.AddScoped<RoleService>();
        services.AddScoped<PermissionService>();

        return services;
    }
}

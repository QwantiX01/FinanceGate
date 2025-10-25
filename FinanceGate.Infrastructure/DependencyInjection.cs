using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Application.Interfaces.User;
using FinanceGate.Infrastructure.Data.Repositories;
using FinanceGate.Infrastructure.Services.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceGate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Authentication Services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IAuthorizationService, AuthorizationService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IPermissionService, PermissionService>();
        services.AddSingleton<IRoleValidator, RoleValidator>();

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserCompanyRepository, UserCompanyRepository>();

        return services;
    }
}

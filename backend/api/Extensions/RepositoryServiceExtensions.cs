using api.Interfaces;
using api.Repositories;
using api.Services;

namespace api.Extensions;

public static class RepositoryServiceExtensions
{
    public static IServiceCollection AddRepositoryService(this IServiceCollection services)
    {
        services.AddScoped<IAccountRepository, AccountRepository>(); // Dependency Injection
        // services.AddScoped<IMemberRepository, MemberRepository>();
        // services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenService, TokenService>();
        // services.AddScoped<IPhotoModifySaveService, PhotoModifySaveService>();
        // services.AddScoped<IPhotoService, PhotoService>();

        return services;
    }
}

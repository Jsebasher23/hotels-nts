using Hotels.Application.Interfaces;
using Hotels.Infrastructure.Auth;
using Hotels.Infrastructure.Persistence;
using Hotels.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hotels.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"] ?? "Sqlite";
        var connectionString = configuration.GetConnectionString("HotelsDb")
            ?? throw new InvalidOperationException("Connection string 'HotelsDb' not found.");

        services.AddDbContext<HotelsDbContext>(options =>
        {
            if (provider == "SqlServer")
                options.UseSqlServer(connectionString);
            else
                options.UseSqlite(connectionString);
        });

        services.AddScoped<IHotelRepository, HotelRepository>();
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<AdminCredentials>(configuration.GetSection(AdminCredentials.SectionName));
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
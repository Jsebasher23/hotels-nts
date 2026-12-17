using Hotels.Application.Interfaces;
using Hotels.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hotels.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IHotelService, HotelService>();
        return services;
    }
}

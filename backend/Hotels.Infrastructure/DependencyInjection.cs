using System;
using System.Collections.Generic;
using System.Text;
using Hotels.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hotels.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
        {
            var provider = configuration["Database:Provider"] ?? "Sqlite";
            var connectionString = configuration.GetConnectionString("HotelsDb")
                ?? throw new InvalidOperationException("Connection string 'HotelDb' not found.");
            service.AddDbContext<HotelsDbContext>(options =>
            {
                if (provider == "SqlServer")
                    options.UseSqlServer(connectionString);
                else
                    options.UseSqlite(connectionString);
            });

            return service;
        }
    }
}

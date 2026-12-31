using Cookbook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cookbook.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra il DbContext su PostgreSQL; ConnectionStrings:Default è la connection string.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Manca ConnectionStrings:Default.");
        services.AddDbContext<CookbookDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}

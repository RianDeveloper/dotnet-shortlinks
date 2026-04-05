using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShortLinks.Domain;

namespace ShortLinks.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddShortLinksInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'Default' is missing.");
        }

        services.AddDbContext<ShortLinksDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IShortLinkRepository, ShortLinkRepository>();
        return services;
    }
}

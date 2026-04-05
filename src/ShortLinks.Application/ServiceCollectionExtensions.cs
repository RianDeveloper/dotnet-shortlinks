using Microsoft.Extensions.DependencyInjection;

namespace ShortLinks.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddShortLinkApplication(this IServiceCollection services)
    {
        services.AddSingleton<ILinkCodeGenerator, LinkCodeGenerator>();
        services.AddOptions<ShortLinkAppOptions>();
        services.AddScoped<ShortLinkAppService>();
        return services;
    }
}

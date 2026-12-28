using Microsoft.Extensions.DependencyInjection;

namespace incikit;

public static class IncikitServiceCollectionExtensions
{
    /// <summary>
    /// Adds Incikit services to the application's dependency injection container.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configureOptions">An action to configure <see cref="IncikitOptions"/>.</param>
    public static IServiceCollection AddIncikit(this IServiceCollection services, Action<IncikitOptions> configureOptions)
    {
        var options = new IncikitOptions();
        configureOptions(options);

        if (options.NotifyAdminEmail is not null)
        {
            // Could setup a service for sending emails, but for now just store options.
        }

        services.AddSingleton<IncikitOptions>(options);
        services.AddSingleton<IIncikit, IncikitImplementation>();

        return services;
    }
}
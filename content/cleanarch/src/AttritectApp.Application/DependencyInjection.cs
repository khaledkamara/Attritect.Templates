using Microsoft.Extensions.DependencyInjection;

namespace AttritectApp.Application;

/// <summary>Registers the Application layer.</summary>
public static class DependencyInjection
{
    /// <summary>The assembly with the page models, events and translations (scanned by the engine).</summary>
    public static System.Reflection.Assembly Assembly => typeof(DependencyInjection).Assembly;

    /// <summary>Application services that aren't engine pages (use cases you write by hand).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services;
    }
}

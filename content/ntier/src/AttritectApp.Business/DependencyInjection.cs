using Microsoft.Extensions.DependencyInjection;

namespace AttritectApp.Business;

/// <summary>Registers the business tier.</summary>
public static class DependencyInjection
{
    /// <summary>The assembly with the page models, events and translations (scanned by the engine).</summary>
    public static System.Reflection.Assembly Assembly => typeof(DependencyInjection).Assembly;

    /// <summary>Business services that aren't engine pages (use cases you write by hand).</summary>
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services;
    }
}

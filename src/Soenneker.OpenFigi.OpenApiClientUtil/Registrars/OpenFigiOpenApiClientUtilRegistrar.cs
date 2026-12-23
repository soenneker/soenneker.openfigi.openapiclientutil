using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.OpenFigi.HttpClients.Registrars;
using Soenneker.OpenFigi.OpenApiClientUtil.Abstract;

namespace Soenneker.OpenFigi.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class OpenFigiOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="OpenFigiOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddOpenFigiOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddOpenFigiOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IOpenFigiOpenApiClientUtil, OpenFigiOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="OpenFigiOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddOpenFigiOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddOpenFigiOpenApiHttpClientAsSingleton()
                .TryAddScoped<IOpenFigiOpenApiClientUtil, OpenFigiOpenApiClientUtil>();

        return services;
    }
}

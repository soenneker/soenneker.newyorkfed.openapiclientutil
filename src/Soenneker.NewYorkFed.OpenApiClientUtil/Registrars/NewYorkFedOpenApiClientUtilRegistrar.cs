using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.NewYorkFed.HttpClients.Registrars;
using Soenneker.NewYorkFed.OpenApiClientUtil.Abstract;

namespace Soenneker.NewYorkFed.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class NewYorkFedOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="NewYorkFedOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddNewYorkFedOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddNewYorkFedOpenApiHttpClientAsSingleton()
                .TryAddSingleton<INewYorkFedOpenApiClientUtil, NewYorkFedOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="NewYorkFedOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddNewYorkFedOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddNewYorkFedOpenApiHttpClientAsSingleton()
                .TryAddScoped<INewYorkFedOpenApiClientUtil, NewYorkFedOpenApiClientUtil>();

        return services;
    }
}

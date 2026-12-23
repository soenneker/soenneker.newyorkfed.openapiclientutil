using Soenneker.NewYorkFed.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.NewYorkFed.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface INewYorkFedOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<NewYorkFedOpenApiClient> Get(CancellationToken cancellationToken = default);
}


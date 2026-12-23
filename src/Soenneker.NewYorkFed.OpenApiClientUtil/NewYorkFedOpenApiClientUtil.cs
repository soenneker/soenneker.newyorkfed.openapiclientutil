using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.NewYorkFed.HttpClients.Abstract;
using Soenneker.NewYorkFed.OpenApiClientUtil.Abstract;
using Soenneker.NewYorkFed.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.NewYorkFed.OpenApiClientUtil;

public sealed class NewYorkFedOpenApiClientUtil : INewYorkFedOpenApiClientUtil
{
    private readonly AsyncSingleton<NewYorkFedOpenApiClient> _client;

    public NewYorkFedOpenApiClientUtil(INewYorkFedOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<NewYorkFedOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new NewYorkFedOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<NewYorkFedOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}


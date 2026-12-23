using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.OpenFigi.HttpClients.Abstract;
using Soenneker.OpenFigi.OpenApiClientUtil.Abstract;
using Soenneker.OpenFigi.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.OpenFigi.OpenApiClientUtil;

public sealed class OpenFigiOpenApiClientUtil : IOpenFigiOpenApiClientUtil
{
    private readonly AsyncSingleton<OpenFigiOpenApiClient> _client;

    public OpenFigiOpenApiClientUtil(IOpenFigiOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<OpenFigiOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new OpenFigiOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<OpenFigiOpenApiClient> Get(CancellationToken cancellationToken = default)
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


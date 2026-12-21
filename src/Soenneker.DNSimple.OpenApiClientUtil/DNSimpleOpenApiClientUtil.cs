using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.DNSimple.Client.Abstract;
using Soenneker.DNSimple.OpenApiClient;
using Soenneker.DNSimple.OpenApiClientUtil.Abstract;
using Soenneker.Extensions.ValueTask;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.DNSimple.OpenApiClientUtil;

/// <inheritdoc cref="IDNSimpleOpenApiClientUtil" />
public sealed class DNSimpleOpenApiClientUtil : IDNSimpleOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<DNSimpleOpenApiClient> _client;

    public DNSimpleOpenApiClientUtil(IDNSimpleClientUtil httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<DNSimpleOpenApiClient>(httpClientUtil, CreateClient);
    }

    private static async ValueTask<DNSimpleOpenApiClient> CreateClient(object state, CancellationToken token)
    {
        var httpClientUtil = (IDNSimpleClientUtil)state;
        HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

        return new DNSimpleOpenApiClient(requestAdapter);
    }

    public ValueTask<DNSimpleOpenApiClient> Get(CancellationToken cancellationToken = default)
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

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class DiscoveryClient(HttpClient client, IServerResolver serverResolver, IMemoryCache cache, IOptions<DiscoveryClientOptions> options) : IDiscoveryClient
{
    private DiscoveryClientOptions Options => options.Value;

    async Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var baseUri = await serverResolver.ResolveAsync(request, ct).ConfigureAwait(false);
        var uri = new Uri(baseUri, OpenIdProviderMetadataNames.Discovery);

        return await cache.GetOrCreateAsync(new CacheKey(nameof(DiscoveryClient), uri), entry =>
        {
            entry.SetAbsoluteExpiration(Options.CacheTimeout);
            return OpenIdConnectConfigurationRetriever.GetAsync(uri.ToString(), client, ct);
        }).ConfigureAwait(false);
    }
    internal record CacheKey(string Name, Uri Uri);
}

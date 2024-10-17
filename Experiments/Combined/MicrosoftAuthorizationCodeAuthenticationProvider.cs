// This file is licensed to you under the MIT License.

using Microsoft.Extensions.Caching.Memory;
using OAuth;
using ReactiveAuthentication;

class MicrosoftAuthorizationCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) :
    AuthorizationCodeAuthenticationProvider(client, discoveryClient, scopeProviders, cache, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/users")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "AuthorizationCode";
}

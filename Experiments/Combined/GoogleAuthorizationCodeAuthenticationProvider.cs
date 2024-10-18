// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;

class GoogleAuthorizationCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) :
    AuthorizationCodeAuthenticationProvider(client, discoveryClient, scopeProviders, cache, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://people.googleapis.com/v1/people/me?personFields=names")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "AuthorizationCode";
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;

class GithubAuthorizationCodeAuthenticationProvider(HttpClient client, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) :
    AuthorizationCodeAuthenticationProvider(client, new GithubDicoveryClient(), scopeProviders, cache, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://api.github.com/user")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "AuthorizationCode";
}

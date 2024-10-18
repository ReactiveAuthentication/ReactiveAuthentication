// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;

class FacebookAuthorizationCodeAuthenticationProvider(HttpClient client, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) :
    AuthorizationCodeAuthenticationProvider(client, new FacebookAuthorizationCodeDicoveryClient(), scopeProviders, cache, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://graph.facebook.com/me")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "AuthorizationCode";

    protected async override Task<TokenResponse> ExtractTokenResponseAsync(HttpContent content, CancellationToken ct) =>
        // Facebook token response has `bearer` but Authorization request header requires `Bearer`
        await base.ExtractTokenResponseAsync(content, ct) with { TokenType = "Bearer" };
}

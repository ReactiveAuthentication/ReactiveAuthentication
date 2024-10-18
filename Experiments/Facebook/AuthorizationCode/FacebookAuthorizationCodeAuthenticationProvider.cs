// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using ReactiveAuthentication.OAuth;

namespace FacebookGraphAuthorizationCode;

internal class FacebookAuthorizationCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) : AuthorizationCodeAuthenticationProvider(client, discoveryClient, scopeProviders, cache, optionsResolver)
{
    protected async override Task<TokenResponse> ExtractTokenResponseAsync(HttpContent content, CancellationToken ct) =>
        // Facebook token response has `bearer` but Authorization request header requires `Bearer`
        await base.ExtractTokenResponseAsync(content, ct) with { TokenType = "Bearer" };
}

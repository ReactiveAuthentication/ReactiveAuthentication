// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.Handler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class ClientCredentialsAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, ICredentialsResolver credentialsResolver, IEnumerable<IScopeProvider> scopeProviders) : IAuthenticationProvider
{
    public virtual Task<bool> MatchesAsync(HttpRequestMessage _, Challenge __, CancellationToken ___) => Task.FromResult(true);

    public virtual Task<bool> IsOkAsync(HttpResponseMessage _, CancellationToken __) => Task.FromResult(true); // TODO:

    async Task IAuthenticationProvider.UpgradeAsync(HttpRequestMessage request, Challenge _, CancellationToken ct)
    {
        var tokenResponse = await GetTokenAsync(request, ct).ConfigureAwait(false);
        request.Headers.Authorization = new AuthenticationHeaderValue(tokenResponse.TokenType, tokenResponse.AccessToken);
    }

    private async Task<AccessTokenResponse> GetTokenAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var scopes = await GetScopesAsync(request, ct).ConfigureAwait(false);
        var metadata = await discoveryClient.DiscoveryAsync(request, ct).ConfigureAwait(false);

        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, metadata.TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.ClientCredentials,
                [OpenIdConnectParameterNames.Scope] = scopes
            })
        };

        await Authenticate(request, tokenRequest, ct).ConfigureAwait(false);

        var response = await client.SendAsync(tokenRequest).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>().ConfigureAwait(false) ?? throw new Exception();
        return body;
    }

    private async Task<string> GetScopesAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var scopes = new List<string>();
        foreach (var item in scopeProviders.Matching(request))
        {
            scopes.AddRange(await item.GetScopesAsync(request, ct).ConfigureAwait(false));
        }

        return string.Join(' ', scopes);
    }

    private async Task Authenticate(HttpRequestMessage originalRequest, HttpRequestMessage tokenRequest, CancellationToken ct)
    {
        var credentials = await credentialsResolver.ResolveAsync(originalRequest, ct).ConfigureAwait(false);
        tokenRequest.Headers.Authorization = new AuthenticationHeaderValue(AuthenticationSchemes.Basic.ToString(),
            Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{credentials.ClientId}:{credentials.ClientSecret}")));
    }
}

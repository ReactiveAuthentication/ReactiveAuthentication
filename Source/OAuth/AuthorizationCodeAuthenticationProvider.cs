// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.Handler;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace ReactiveAuthentication.OAuth;

public class AuthorizationCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IMemoryCache cache, IOptionsResolver<AuthorizationCodeOptions> optionsResolver) : IAuthenticationProvider
{
    private static readonly MediaTypeWithQualityHeaderValue applicationJson = MediaTypeWithQualityHeaderValue.Parse(Application.Json);

    public virtual Task<bool> MatchesAsync(HttpRequestMessage request, Challenge challenge, CancellationToken ct) => Task.FromResult(true);

    Task<bool> IAuthenticationProvider.IsOkAsync(HttpResponseMessage _, CancellationToken __) => Task.FromResult(true); // TODO:

    async Task IAuthenticationProvider.UpgradeAsync(HttpRequestMessage request, Challenge _, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);

        //TODO: construct unique cache key
        var tokenResponse = await cache.GetOrCreateAsync(request.RequestUri, async entry =>
        {
            var metadata = await discoveryClient.DiscoveryAsync(request, ct).ConfigureAwait(false) ?? throw new Exception();
            var scopes = await GetScopesAsync(request, ct).ConfigureAwait(false);

            var uri = new Uri(metadata.AuthorizationEndpoint);
            var parameters = HttpUtility.ParseQueryString(uri.Query);
            parameters.Add("response_type", "code");
            parameters.Add("client_id", options.ClientId);
            parameters.Add("redirect_uri", options.RedirectUri);
            parameters.Add("scope", scopes);
            var authorizationUri = new UriBuilder(uri)
            {
                Query = parameters.ToString()
            };

            var code = await options.RedirectToAuthorizationCallback(authorizationUri.Uri);
            //TODO: configure expiry
            return await GetTokenAsync(metadata, code, options, ct).ConfigureAwait(false);
        }).ConfigureAwait(false);

        request.Headers.Authorization = new AuthenticationHeaderValue(tokenResponse.TokenType, tokenResponse.AccessToken);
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

    private async Task<TokenResponse> GetTokenAsync(OpenIdConnectConfiguration metadata, string code, AuthorizationCodeOptions options, CancellationToken ct)
    {
        var exchangeRequest = new HttpRequestMessage(HttpMethod.Post, metadata.TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [OpenIdConnectParameterNames.GrantType] = "authorization_code",
                [OpenIdConnectParameterNames.ClientId] = options.ClientId,
                [OpenIdConnectParameterNames.ClientSecret] = options.ClientSecret,
                [OpenIdConnectParameterNames.RedirectUri] = options.RedirectUri,
                [OpenIdConnectParameterNames.Code] = code
            })
        };
        exchangeRequest.Headers.Accept.Add(applicationJson);

        var exchangeResponse = await client.SendAsync(exchangeRequest, ct).ConfigureAwait(false);
        var tokenResponse = await ExtractTokenResponseAsync(exchangeResponse.Content, ct).ConfigureAwait(false);

        if (tokenResponse.Error is not null) // TODO: Naive
        {
            throw new Exception(tokenResponse.Error.ToString());
        }

        return tokenResponse;
    }

    protected virtual async Task<TokenResponse> ExtractTokenResponseAsync(HttpContent content, CancellationToken ct)
    {
        var accessTokenResponse = await content.ReadFromJsonAsync<AccessTokenResponse>(ct).ConfigureAwait(false) ?? throw new Exception();
        return new TokenResponse(accessTokenResponse.Error, accessTokenResponse.TokenType, accessTokenResponse.AccessToken);
    }

    public record TokenResponse(object Error, string TokenType, string AccessToken);
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.Handler;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ReactiveAuthentication.OAuth;

public class DeviceCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IOptionsResolver<DeviceCodeOptions> optionsResolver) : IAuthenticationProvider
{
    private static readonly MediaTypeWithQualityHeaderValue applicationJson = MediaTypeWithQualityHeaderValue.Parse(Application.Json);

    public virtual Task<bool> MatchesAsync(HttpRequestMessage _, Challenge __, CancellationToken ___) => Task.FromResult(true);

    public virtual Task<bool> IsOkAsync(HttpResponseMessage _, CancellationToken __) => Task.FromResult(true); // TODO:

    async Task IAuthenticationProvider.UpgradeAsync(HttpRequestMessage request, Challenge _, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);

        var metadata = await discoveryClient.DiscoveryAsync(request, ct).ConfigureAwait(false) ?? throw new Exception();
        var scopes = await GetScopesAsync(request, ct).ConfigureAwait(false);

        var codeResponse = await GetCodeAsync(metadata, scopes, options, ct).ConfigureAwait(false);
        options.RedirectToAuthorizationCallback(codeResponse.VerificationAddress, codeResponse.UserCode);

        var tokenResponse = await GetTokenAsync(metadata, codeResponse, options, ct).WaitAsync(options.TokenPollingTimeout, TimeProvider.System).ConfigureAwait(false);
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

    private async Task<DeviceAuthorizationResponse> GetCodeAsync(OpenIdConnectConfiguration metadata, string scopes, DeviceCodeOptions options, CancellationToken ct)
    {
        var codeRequest = new HttpRequestMessage(HttpMethod.Post, metadata.DeviceAuthorizationEndpoint)
        {
            Content = BuildCodeRequestContent(scopes, options)
        };
        codeRequest.Headers.Accept.Add(applicationJson);

        var deviceFlowResponse = await client.SendAsync(codeRequest, ct).ConfigureAwait(false);
        var codeResponse = await deviceFlowResponse.Content.ReadFromJsonAsync<DeviceAuthorizationResponse>(ct).ConfigureAwait(false) ?? throw new Exception();

        return codeResponse;
    }

    private async Task<TokenResponse> GetTokenAsync(OpenIdConnectConfiguration metadata, DeviceAuthorizationResponse codeResponse, DeviceCodeOptions options, CancellationToken ct)
    {
        while (true)
        {
            var exchangeRequest = new HttpRequestMessage(HttpMethod.Post, metadata.TokenEndpoint)
            {
                Content = BuildTokenRequestContent(codeResponse, options)
            };
            exchangeRequest.Headers.Accept.Add(applicationJson);

            var exchangeResponse = await client.SendAsync(exchangeRequest, ct).ConfigureAwait(false);
            var tokenResponse = await ExtractTokenResponseAsync(exchangeResponse.Content, ct).ConfigureAwait(false);

            if (tokenResponse.Error is null) // TODO: Naive
            {
                return tokenResponse;
            }

            await Task.Delay(TimeSpan.FromSeconds(codeResponse.Interval), ct).ConfigureAwait(false);
        }
    }

    protected virtual async Task<TokenResponse> ExtractTokenResponseAsync(HttpContent content, CancellationToken ct)
    {
        var accessTokenResponse = await content.ReadFromJsonAsync<AccessTokenResponse>(ct).ConfigureAwait(false) ?? throw new Exception();
        return new TokenResponse(accessTokenResponse.Error, accessTokenResponse.TokenType, accessTokenResponse.AccessToken);
    }

    protected virtual HttpContent BuildCodeRequestContent(string scopes, DeviceCodeOptions options) => new FormUrlEncodedContent(new Dictionary<string, string>
    {
        [OpenIdConnectParameterNames.ClientId] = options.ClientId,
        [OpenIdConnectParameterNames.Scope] = scopes
    });

    protected virtual HttpContent BuildTokenRequestContent(DeviceAuthorizationResponse codeResponse, DeviceCodeOptions options) => new FormUrlEncodedContent(new Dictionary<string, string>
    {
        [OpenIdConnectParameterNames.ClientId] = options.ClientId,
        [OpenIdConnectParameterNames.ClientSecret] = options.ClientSecret,
        [Vocabulary.DeviceCode] = codeResponse.DeviceVerificationCode,
        [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.DeviceCode
    });

    public record TokenResponse(object Error, string TokenType, string AccessToken);
}

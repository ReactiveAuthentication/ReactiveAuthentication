// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using static FacebookDeviceCodeAuthenticationProvider.FacebookAccessTokenResponse;

public class FacebookDeviceCodeAuthenticationProvider(HttpClient client, IEnumerable<IScopeProvider> scopeProviders, IOptionsResolver<DeviceCodeOptions> optionsResolver) :
    DeviceCodeAuthenticationProvider(client, new FacebookDeviceCodeDicoveryClient(), scopeProviders, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://graph.facebook.com/me")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "DeviceCode";

    protected override HttpContent BuildCodeRequestContent(string scopes, DeviceCodeOptions options) =>
        new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [OpenIdConnectParameterNames.AccessToken] = options.ClientId,
            [OpenIdConnectParameterNames.Scope] = scopes
        });

    protected override HttpContent BuildTokenRequestContent(DeviceAuthorizationResponse codeResponse, DeviceCodeOptions options) =>
        new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [OpenIdConnectParameterNames.AccessToken] = options.ClientId,
            [OpenIdConnectParameterNames.ClientSecret] = options.ClientSecret,
            [OpenIdConnectParameterNames.Code] = codeResponse.DeviceVerificationCode,
            [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.DeviceCode
        });

    protected async override Task<TokenResponse> ExtractTokenResponseAsync(HttpContent content, CancellationToken ct)
    {
        var accessTokenResponse = await content.ReadFromJsonAsync<FacebookAccessTokenResponse>(ct).ConfigureAwait(false) ?? throw new Exception();
        return new TokenResponse(accessTokenResponse.Error, "Bearer", accessTokenResponse.AccessToken);
    }

    public record FacebookAccessTokenResponse(
        [property: JsonPropertyName(OpenIdConnectParameterNames.AccessToken)] string AccessToken,
        [property: JsonPropertyName(OpenIdConnectParameterNames.Error)] FacebookError Error)
    {
        public record FacebookError(
            [property: JsonPropertyName("error_user_title")] string ErrorUserTitle,
            [property: JsonPropertyName("error_user_msg")] string ErrorUserMessage);
    }
}

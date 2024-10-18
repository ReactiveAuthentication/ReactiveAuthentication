// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;

public class FacebookAuthorizationCodeDicoveryClient : IDiscoveryClient
{
    async Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __) =>
        new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://graph.facebook.com/v20.0/oauth/access_token",
            AuthorizationEndpoint = "https://www.facebook.com/v20.0/dialog/oauth"
        };
}

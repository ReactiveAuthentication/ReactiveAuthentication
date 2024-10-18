// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;

namespace FacebookGraph;

public class FacebookDicoveryClient : IDiscoveryClient
{
    Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __)
    {
        var result = new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://graph.facebook.com/v20.0/oauth/access_token",
            AuthorizationEndpoint = "https://www.facebook.com/v20.0/dialog/oauth"
        };
        return Task.FromResult<OpenIdConnectConfiguration?>(result);
    }
}

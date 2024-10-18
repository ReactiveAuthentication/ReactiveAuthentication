// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;

namespace Github;

public class GithubDicoveryClient : IDiscoveryClient
{
    Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __)
    {
        var result = new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://github.com/login/oauth/access_token",
            AuthorizationEndpoint = "https://github.com/login/oauth/authorize"
        };
        return Task.FromResult<OpenIdConnectConfiguration?>(result);
    }
}

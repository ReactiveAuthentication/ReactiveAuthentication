// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;

public class GithubDicoveryClient : IDiscoveryClient
{
    async Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __) =>
        new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://github.com/login/oauth/access_token",
            AuthorizationEndpoint = "https://github.com/login/oauth/authorize",
            DeviceAuthorizationEndpoint = "https://github.com/login/device/code"
        };
}

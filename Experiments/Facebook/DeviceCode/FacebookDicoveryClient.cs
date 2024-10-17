// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;

namespace FacebookGraph;

public class FacebookDicoveryClient : IDiscoveryClient
{
    Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __)
    {
        var result = new OpenIdConnectConfiguration { TokenEndpoint = "https://graph.facebook.com/device/login_status" };
        result.DeviceAuthorizationEndpoint = "https://graph.facebook.com/device/login";
        return Task.FromResult<OpenIdConnectConfiguration?>(result);
    }
}

// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;

public class FacebookDeviceCodeDicoveryClient : IDiscoveryClient
{
    async Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __) =>
        new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://graph.facebook.com/device/login_status",
            DeviceAuthorizationEndpoint = "https://graph.facebook.com/device/login"
        };
}

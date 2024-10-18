// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;

public class FacebookDeviceCodeDicoveryClient : IDiscoveryClient
{
    async Task<OpenIdConnectConfiguration?> IDiscoveryClient.DiscoveryAsync(HttpRequestMessage _, CancellationToken __) =>
        new OpenIdConnectConfiguration
        {
            TokenEndpoint = "https://graph.facebook.com/device/login_status",
            DeviceAuthorizationEndpoint = "https://graph.facebook.com/device/login"
        };
}

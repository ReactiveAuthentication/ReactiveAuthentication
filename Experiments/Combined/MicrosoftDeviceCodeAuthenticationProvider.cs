// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net;

class MicrosoftDeviceCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IOptionsResolver<DeviceCodeOptions> optionsResolver) :
    DeviceCodeAuthenticationProvider(client, discoveryClient, scopeProviders, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/users")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "DeviceCode";

    public async override Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken _) =>
        response.StatusCode != HttpStatusCode.Unauthorized;
}

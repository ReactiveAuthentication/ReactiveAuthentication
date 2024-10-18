// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net;

class MicrosoftClientCredentialsAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, ICredentialsResolver credentialsResolver, IEnumerable<IScopeProvider> scopeProviders) :
    ClientCredentialsAuthenticationProvider(client, discoveryClient, credentialsResolver, scopeProviders)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) =>
        request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/users")
        && request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator)
        && authenticator == "ClientCredentials";

    public async override Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken _) =>
        response.StatusCode != HttpStatusCode.Unauthorized;
}

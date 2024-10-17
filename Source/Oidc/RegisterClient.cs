// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Oidc;

public class RegisterClient(HttpClient client, IDiscoveryClient discoveryClient)
{
    public async Task<ClientRegistrationResponse?> RegisterAsync(HttpRequestMessage request, Uri redirectUri, CancellationToken cancellationToken = default)
    {
        var metadata = await discoveryClient.DiscoveryAsync(request, cancellationToken).ConfigureAwait(false);
        var content = new ClientMetadata(
            RedirectUris: [redirectUri],
            GrantTypes: [OpenIdConnectGrantTypes.AuthorizationCode, OpenIdConnectGrantTypes.RefreshToken],
            ClientName: "ReactiveAuthentication",
            TokenEndpointAuthMethod: OAuth.Vocabulary.ClientSecretPost);
        var response = await client.PostAsJsonAsync(metadata.RegistrationEndpoint, content, cancellationToken).ConfigureAwait(false);

        return await response.Content.ReadFromJsonAsync<ClientRegistrationResponse>(cancellationToken);
    }
}

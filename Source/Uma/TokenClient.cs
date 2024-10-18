// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using DPoP;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Uma;

public class TokenClient(HttpClient httpClient, IEnumerable<ISigningAlgorithmProvider> signingAlgorithmProviders)
{
    public async Task<AccessTokenResponse?> GenerateTokenAsync(OpenIdConnectConfiguration discoveryMetadata, string ticket, ClaimTokenParameters parameters)
    {
        if (discoveryMetadata?.TokenEndpoint == null)
        {
            return null;
        }

        var request = new HttpRequestMessage(HttpMethod.Post, discoveryMetadata.TokenEndpoint)
        {
            Content = parameters.ToContent(ticket)
        };

        if (signingAlgorithmProviders.Match(discoveryMetadata.DPoPSigningAlgValuesSupported, out var signingAlgorithmProvider))
        {
            var proof = Authentication.GenerateProof(signingAlgorithmProvider, HttpMethod.Post, discoveryMetadata.TokenEndpoint);
            request.Headers.Add(DPoP.Vocabulary.Scheme, proof);
        }

        var response = await httpClient.SendAsync(request).ConfigureAwait(false);

        return await response.Content.ReadFromJsonAsync<AccessTokenResponse>();
    }
}

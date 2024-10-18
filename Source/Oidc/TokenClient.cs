// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using DPoP;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ReactiveAuthentication.OAuth;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Oidc;

// TODO: Move to OAuth and extract scope provider.
public class TokenClient(HttpClient client, IDiscoveryClient discoveryClient, ICredentialsResolver credentialsResolver, IEnumerable<ISigningAlgorithmProvider> signingAlgorithmProviders) : ITokenClient
{
    public async Task<TokenResponse?> GenerateTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        var metadata = await discoveryClient.DiscoveryAsync(request, cancellationToken);
        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, metadata.TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.ClientCredentials,
                [OpenIdConnectParameterNames.Scope] = $"{OpenIdConnectScope.OpenId} webid" // TODO: This is Solid-OIDC.
            })
        };

        var credentials = await credentialsResolver.ResolveAsync(tokenRequest, cancellationToken).ConfigureAwait(false);
        tokenRequest.Headers.Authorization = new AuthenticationHeaderValue(AuthenticationSchemes.Basic.ToString(),
            Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{credentials.ClientId}:{credentials.ClientSecret}")));

        if (signingAlgorithmProviders.Match(metadata.DPoPSigningAlgValuesSupported, out var signingAlgorithmProvider))
        {
            var proof = Authentication.GenerateProof(signingAlgorithmProvider, HttpMethod.Post, metadata.TokenEndpoint);
            tokenRequest.Headers.Add(DPoP.Vocabulary.Scheme, proof);
        }

        var response = await client.SendAsync(tokenRequest).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TokenResponse>().ConfigureAwait(false);
    }
}

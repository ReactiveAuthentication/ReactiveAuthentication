// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using DPoP;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;
using ReactiveAuthentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Uma;

public class AuthenticationProvider(IEnumerable<IClaimTokenProvider> claimTokenProviders, IEnumerable<ISigningAlgorithmProvider> signingAlgorithmProviders, TokenClient tokenClient) : IAuthenticationProvider
{
    private readonly Dictionary<string, (DateTimeOffset IssuedAt, AccessTokenResponse? Response, string Proof)> cache = [];

    public virtual Task<bool> MatchesAsync(HttpRequestMessage _, Challenge challenge, CancellationToken __) => Task.FromResult(challenge.Scheme == "UMA");

    Task<bool> IAuthenticationProvider.IsOkAsync(HttpResponseMessage _, CancellationToken __) => Task.FromResult(true); // TODO:

    public async Task UpgradeAsync(HttpRequestMessage request, Challenge challenges, CancellationToken cancellationToken = default)
    {
        //var parameters = WwwAuthenticateParameters.CreateFromAuthenticationHeaders(Convert(challenges), Vocabulary.Scheme);
        //var asUri = new Uri(parameters[Vocabulary.AsUri]);
        //var ticket = parameters[Vocabulary.Ticket];

        //if (!cache.TryGetValue(ticket, out var tokenResponse) ||
        //    tokenResponse.IssuedAt.AddSeconds(tokenResponse.Response.ExpiresInSeconds ?? 60).AddSeconds(-30) <= DateTimeOffset.UtcNow)
        //{
        //    foreach (var provider in claimTokenProviders)
        //    {
        //        var claimTokenParameters = await provider.GetTokenAsync(request, cancellationToken).ConfigureAwait(false);
        //        var discoveryUri = new Uri(asUri, Vocabulary.Discovery);
        //        var metadata = await DiscoveryClient.DiscoveryAsync(discoveryUri, cancellationToken).ConfigureAwait(false);
        //        var token = await tokenClient.GenerateTokenAsync(metadata, ticket, claimTokenParameters).ConfigureAwait(false);

        //        string? proof = null;
        //        if (signingAlgorithmProviders.Match(metadata.DPoPSigningAlgValuesSupported, out var signingAlgorithmProvider))
        //        {
        //            proof = Authentication.GenerateProof(signingAlgorithmProvider, request.Method, request.RequestUri.ToString());
        //        }

        //        tokenResponse = (DateTimeOffset.UtcNow, token, proof);
        //        cache[ticket] = tokenResponse;
        //    }
        //}

        //request.Headers.Authorization = new AuthenticationHeaderValue(tokenResponse.Response.TokenType, tokenResponse.Response.AccessToken);
        //if (tokenResponse.Proof is not null)
        //{
        //    request.Headers.Add(DPoP.Vocabulary.Scheme, tokenResponse.Proof);
        //}
    }

    private static HttpResponseHeaders Convert(IEnumerable<AuthenticationHeaderValue> challenges)
    {
        var response = new HttpResponseMessage();
        foreach (var challenge in challenges)
        {
            response.Headers.WwwAuthenticate.Add(challenge);
        }

        return response.Headers;
    }

    private readonly Func<AuthenticationHeaderValue, bool> isUmaScheme = header => header.Scheme == "UMA";
}

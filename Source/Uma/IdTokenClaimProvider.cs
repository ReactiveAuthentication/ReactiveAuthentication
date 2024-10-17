// Licensed under the MIT License. See LICENSE in the project root for license information.

using Oidc;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Uma;

public class IdTokenClaimProvider(Oidc.ITokenClient tokenClient) : IClaimTokenProvider
{
    private (DateTimeOffset IssuedAt, TokenResponse? Response) cache = (DateTimeOffset.MinValue, null);

    public async Task<ClaimTokenParameters> GetTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        if (cache.Response is null || cache.IssuedAt.AddSeconds(cache.Response.ExpiresInSeconds ?? 60).AddSeconds(-30) <= DateTimeOffset.UtcNow)
        {
            cache = (DateTimeOffset.UtcNow, await tokenClient.GenerateTokenAsync(request, cancellationToken).ConfigureAwait(false));
        }

        return new ClaimTokenParameters(cache.Response.IdToken, Oidc.Vocabulary.IdTokenClaimTokenFormat);
    }
}

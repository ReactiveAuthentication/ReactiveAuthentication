// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using ReactiveAuthentication.Handler;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Oidc;

public class AuthenticationProvider(ITokenClient tokenClient, IMemoryCache cache, IOptions<AuthenticationProviderOptions> options) : IAuthenticationProvider
{
    private AuthenticationProviderOptions Options => options.Value;

    private TimeSpan ExpiryOf(TokenResponse response) => response.ExpiresIn ?? Options.DefaultExpiry;

    public virtual Task<bool> MatchesAsync(HttpRequestMessage _, Challenge __, CancellationToken ___) => Task.FromResult(true);

    Task<bool> IAuthenticationProvider.IsOkAsync(HttpResponseMessage _, CancellationToken __) => Task.FromResult(true); // TODO:

    async Task IAuthenticationProvider.UpgradeAsync(HttpRequestMessage request, Challenge _, CancellationToken cancellation)
    {
        var response = await cache.GetOrCreateAsync(nameof(AuthenticationProvider), entry => Generate(request, entry, cancellation)).ConfigureAwait(false);
        if (response is var (_, tokenType, _, _, _, _, _, _, idToken)) // TODO: Other than using Id token, this is an OAuth authentication provider. Should move there.
        {
            // TODO: Ensure/handle token type & parameters
            request.Headers.Authorization = new AuthenticationHeaderValue(tokenType, idToken);
        }
    }

    private async Task<TokenResponse?> Generate(HttpRequestMessage request, ICacheEntry entry, CancellationToken cancellation)
    {
        var response = await tokenClient.GenerateTokenAsync(request, cancellation).ConfigureAwait(false);
        if (response is null)
        {
            return null;
        }

        var ttl = ExpiryOf(response) - Options.ExpiryBuffer;
        if (ttl > TimeSpan.Zero)
        {
            entry.SetAbsoluteExpiration(ttl);
        }
        else
        {
            entry.SetAbsoluteExpiration(DateTimeOffset.Now);
        }

        return response;
    }
}

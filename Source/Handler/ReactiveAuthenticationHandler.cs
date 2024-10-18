// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.Handler;

public class ReactiveAuthenticationHandler(IEnumerable<IAuthenticationProvider> authenticationProviders, IEnumerable<IChallengeResolver> challengeResolvers, IEnumerable<IRequestCacheKeyProvider> cacheKeyProviders, IMemoryCache? cache, ILogger<ReactiveAuthenticationHandler>? logger = default) : DelegatingHandler // TODO: Non-null logger
{
    private readonly IEnumerable<IAuthenticationProvider> authenticationProviders = authenticationProviders ?? throw new ArgumentNullException(nameof(authenticationProviders));
    private readonly IEnumerable<IChallengeResolver> challengeResolvers = challengeResolvers ?? throw new ArgumentNullException(nameof(challengeResolvers));
    private readonly IEnumerable<IRequestCacheKeyProvider> cacheKeyProviders = cacheKeyProviders ?? throw new ArgumentNullException(nameof(cacheKeyProviders));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage original, CancellationToken ct)
    {
        if (original is null)
        {
            throw new ArgumentNullException(nameof(original));
        }

        logger?.Initiate();

        var cacheKey = (original.RequestUri, original.Properties.TryGetValue("Authenticator", out var authenticatorOption) ? authenticatorOption : string.Empty);
        var cached = cache?.Get<Cached>(cacheKey);
        if (cached is not null)
        {
            logger?.CacheHit(cached.Authenticator.GetType().Name, original.RequestUri.ToString());

            var clone = Clone(original);
            await cached.Authenticator.UpgradeAsync(clone, cached.Challenge, ct).ConfigureAwait(false);

            var responseOfAuthenticated = await base.SendAsync(clone, ct).ConfigureAwait(false);
            if (!await cached.Authenticator.IsOkAsync(responseOfAuthenticated, ct).ConfigureAwait(false))
            {
                logger?.CachedWasNotOk();
                cache?.Remove(cacheKey);
            }
            else
            {
                logger?.CachedWasOk();
                return responseOfAuthenticated;
            }
        }

        var responseOfUnauthenticated = null as HttpResponseMessage;
        foreach (var resolver in challengeResolvers)
        {
            var challenge = null as Challenge;
            try
            {
                if (!await resolver.MatchesAsync(original, ct).ConfigureAwait(false))
                {
                    logger?.ResolverDoesNotMatch();
                    continue;
                }

                challenge = await resolver.ExtractPreemptiveAsync(original, ct).ConfigureAwait(false);
                if (challenge is null)
                {
                    logger?.PreemptiveChallengeIsNull();

                    responseOfUnauthenticated ??= await base.SendAsync(original, ct).ConfigureAwait(false);
                    challenge = await resolver.ExtractReactiveAsync(responseOfUnauthenticated, ct).ConfigureAwait(false);
                    if (challenge is null)
                    {
                        logger?.ReactiveChallengeIsNull();
                        continue;
                    }
                }
            }
            catch (Exception e)
            {
                logger?.ErrorDuringChallengeResolution(e);
                continue;
            }

            foreach (var authenticator in authenticationProviders)
            {
                try
                {
                    if (!await authenticator.MatchesAsync(original, challenge, ct).ConfigureAwait(false))
                    {
                        logger?.AuthenticatorDoesNotMatch(authenticator.GetType().Name, original.RequestUri.ToString());
                        continue;
                    }

                    logger?.UseAuthenticator(authenticator.GetType().Name, original.RequestUri.ToString());

                    var clone = Clone(original);
                    await authenticator.UpgradeAsync(clone, challenge, ct).ConfigureAwait(false);

                    var responseOfAuthenticated = await base.SendAsync(clone, ct).ConfigureAwait(false);
                    if (!await authenticator.IsOkAsync(responseOfAuthenticated, ct).ConfigureAwait(false))
                    {
                        logger?.UpgradedResponseIsNotOk();
                        continue;
                    }

                    cache?.Set(cacheKey, new Cached(challenge, authenticator));
                    return responseOfAuthenticated;
                }
                catch (Exception e)
                {
                    logger?.ErrorDuringAuthentication(e);
                    continue;
                }
            }
        }

        if (responseOfUnauthenticated is null)
        {
            logger?.SendingOriginalRequest();
            responseOfUnauthenticated = await base.SendAsync(original, ct).ConfigureAwait(false);
        }

        logger?.EndOfAlgo();
        return responseOfUnauthenticated;
    }

    HttpRequestMessage Clone(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri)
        {
            Version = original.Version,
            Content = original.Content
        };

        foreach (var header in original.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        foreach (var property in original.Properties)
        {
            clone.Properties[property.Key] = property.Value;
        }

        return clone;
    }
}

record Cached(Challenge Challenge, IAuthenticationProvider Authenticator);

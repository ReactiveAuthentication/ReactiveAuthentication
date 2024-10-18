// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.Handler;

class DefaultChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage _, CancellationToken __) =>
        true;

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) =>
        new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) =>
        null;
}

// This file is licensed to you under the MIT License.

using ReactiveAuthentication;

namespace GoogleApi;

class GoogleChallengeResolver() : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage request, CancellationToken _) => request.RequestUri.Host.EndsWith(".googleapis.com");

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.Handler;

namespace Github;

internal class GithubChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage request, CancellationToken ct) => new Uri("https://api.github.com/").IsBaseOf(request.RequestUri);

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

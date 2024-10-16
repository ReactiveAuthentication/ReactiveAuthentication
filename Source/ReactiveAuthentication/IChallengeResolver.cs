using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication;

public interface IChallengeResolver
{
    Task<bool> MatchesAsync(HttpRequestMessage request, CancellationToken ct);

    Task<Challenge?> ExtractPreemptiveAsync(HttpRequestMessage request, CancellationToken ct);

    Task<Challenge?> ExtractReactiveAsync(HttpResponseMessage response, CancellationToken ct);
}

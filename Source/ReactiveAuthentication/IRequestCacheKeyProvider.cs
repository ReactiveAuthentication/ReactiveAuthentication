using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication;

public interface IRequestCacheKeyProvider
{
    Task<bool> MatchesAsync(HttpRequestMessage request, CancellationToken ct);

    Task<object> CalculateAsync(HttpRequestMessage request, CancellationToken ct);
}

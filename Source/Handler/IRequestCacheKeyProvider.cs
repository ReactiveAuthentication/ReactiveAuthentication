// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.Handler;

public interface IRequestCacheKeyProvider
{
    Task<bool> MatchesAsync(HttpRequestMessage request, CancellationToken ct);

    Task<object> CalculateAsync(HttpRequestMessage request, CancellationToken ct);
}

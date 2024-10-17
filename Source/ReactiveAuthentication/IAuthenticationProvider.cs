// This file is licensed to you under the MIT License.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication;

public interface IAuthenticationProvider
{
    Task<bool> MatchesAsync(HttpRequestMessage request, Challenge challenge, CancellationToken ct);

    Task UpgradeAsync(HttpRequestMessage request, Challenge challenge, CancellationToken ct);

    Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken ct);
}

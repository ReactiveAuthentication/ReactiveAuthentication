// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.Handler;

public interface IAuthenticationProvider
{
    Task<bool> MatchesAsync(HttpRequestMessage request, Challenge challenge, CancellationToken ct);

    Task UpgradeAsync(HttpRequestMessage request, Challenge challenge, CancellationToken ct);

    Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken ct);
}

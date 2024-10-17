// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Oidc;

public interface ITokenClient
{
    Task<TokenResponse?> GenerateTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

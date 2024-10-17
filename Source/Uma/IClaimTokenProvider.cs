// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Uma;

public interface IClaimTokenProvider
{
    Task<ClaimTokenParameters> GetTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

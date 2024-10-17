// This file is licensed to you under the MIT License.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Uma;

public interface IClaimTokenProvider
{
    Task<ClaimTokenParameters> GetTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

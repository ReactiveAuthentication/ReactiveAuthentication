// This file is licensed to you under the MIT License.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public interface ICredentialsResolver
{
    Task<Credentials> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

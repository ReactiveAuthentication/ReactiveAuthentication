// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public interface ICredentialsResolver
{
    Task<Credentials> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

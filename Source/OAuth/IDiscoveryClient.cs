// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public interface IDiscoveryClient
{
    Task<OpenIdConnectConfiguration?> DiscoveryAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

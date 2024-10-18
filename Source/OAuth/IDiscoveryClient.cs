// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public interface IDiscoveryClient
{
    Task<OpenIdConnectConfiguration?> DiscoveryAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

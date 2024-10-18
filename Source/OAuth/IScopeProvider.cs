// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public interface IScopeProvider : IMatchable<HttpRequestMessage>
{
    Task<IEnumerable<string>> GetScopesAsync(HttpRequestMessage request, CancellationToken ct = default);
}

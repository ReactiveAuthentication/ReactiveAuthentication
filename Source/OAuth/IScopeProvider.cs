// This file is licensed to you under the MIT License.

using Api;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public interface IScopeProvider : IMatchable<HttpRequestMessage>
{
    Task<IEnumerable<string>> GetScopesAsync(HttpRequestMessage request, CancellationToken ct = default);
}

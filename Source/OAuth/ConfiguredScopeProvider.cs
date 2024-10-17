// This file is licensed to you under the MIT License.

using Api;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public class ConfiguredScopeProvider(IOptionsResolver<ScopeProviderOptions> optionsResolver) : IScopeProvider
{
    bool IMatchable<HttpRequestMessage>.Matches(HttpRequestMessage _) => true;

    async Task<IEnumerable<string>> IScopeProvider.GetScopesAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);
        return options.Scopes;
    }
}

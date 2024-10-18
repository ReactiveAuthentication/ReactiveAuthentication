// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class ConfiguredScopeProvider(IOptionsResolver<ScopeProviderOptions> optionsResolver) : IScopeProvider
{
    bool IMatchable<HttpRequestMessage>.Matches(HttpRequestMessage _) => true;

    async Task<IEnumerable<string>> IScopeProvider.GetScopesAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);
        return options.Scopes;
    }
}

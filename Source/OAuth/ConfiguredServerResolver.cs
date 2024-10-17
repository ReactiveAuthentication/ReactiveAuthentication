// This file is licensed to you under the MIT License.

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public class ConfiguredServerResolver(IOptionsResolver<ServerResolverOptions> optionsResolver) : IServerResolver
{
    async Task<Uri> IServerResolver.ResolveAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);
        return options.Uri;
    }
}

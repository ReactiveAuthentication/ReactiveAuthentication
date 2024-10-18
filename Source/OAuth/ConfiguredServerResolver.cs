// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class ConfiguredServerResolver(IOptionsResolver<ServerResolverOptions> optionsResolver) : IServerResolver
{
    async Task<Uri> IServerResolver.ResolveAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);
        return options.Uri;
    }
}

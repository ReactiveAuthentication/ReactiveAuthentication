// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Uma;

public static class DiscoveryClient
{
    private static readonly Dictionary<Uri, OpenIdConnectConfiguration> cache = [];

    public static async Task<OpenIdConnectConfiguration?> DiscoveryAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        if (!cache.TryGetValue(uri, out var response))
        {
            response = await OpenIdConnectConfigurationRetriever.GetAsync(uri.ToString(), cancellationToken).ConfigureAwait(false);
            cache.Add(uri, response);
        }

        return response;
    }
}

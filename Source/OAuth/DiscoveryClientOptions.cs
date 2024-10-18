// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;

namespace ReactiveAuthentication.OAuth;

public class DiscoveryClientOptions
{
    public static readonly TimeSpan defaultCacheTimeout = TimeSpan.FromHours(1);

    public TimeSpan CacheTimeout { get; set; } = defaultCacheTimeout;
}

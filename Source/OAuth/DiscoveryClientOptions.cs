using System;

namespace OAuth;

public class DiscoveryClientOptions
{
    public static readonly TimeSpan defaultCacheTimeout = TimeSpan.FromHours(1);

    public TimeSpan CacheTimeout { get; set; } = defaultCacheTimeout;
}

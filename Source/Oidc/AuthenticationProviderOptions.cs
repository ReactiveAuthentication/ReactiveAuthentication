// This file is licensed to you under the MIT License.

using System;

namespace Oidc;

public class AuthenticationProviderOptions
{
    public static readonly TimeSpan defaultExpiryBuffer = TimeSpan.FromSeconds(30);
    public static readonly TimeSpan defaultDefaultExpiry = TimeSpan.FromMinutes(1);

    public TimeSpan DefaultExpiry { get; set; } = defaultDefaultExpiry;

    public TimeSpan ExpiryBuffer { get; set; } = defaultExpiryBuffer;
}

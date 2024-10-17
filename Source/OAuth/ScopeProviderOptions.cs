// This file is licensed to you under the MIT License.

using System.Collections.Generic;

namespace OAuth;

public class ScopeProviderOptions
{
    public IEnumerable<string> Scopes { get; set; }
}

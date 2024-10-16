using System.Collections.Generic;

namespace OAuth;

public class ScopeProviderOptions
{
    public IEnumerable<string> Scopes { get; set; }
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections.Generic;

namespace ReactiveAuthentication.OAuth;

public class ScopeProviderOptions
{
    public IEnumerable<string> Scopes { get; set; }
}

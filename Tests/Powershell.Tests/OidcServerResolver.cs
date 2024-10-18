// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.OAuth;
using System.Diagnostics.CodeAnalysis;

namespace Powershell.Tests;

[ExcludeFromCodeCoverage]
internal class OidcServerResolver(Uri uri) : IServerResolver
{
    public Task<Uri> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default) => Task.FromResult(uri);
}

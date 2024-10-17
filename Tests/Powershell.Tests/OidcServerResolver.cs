// This file is licensed to you under the MIT License.

using OAuth;
using System.Diagnostics.CodeAnalysis;

namespace Powershell.Tests;

[ExcludeFromCodeCoverage]
internal class OidcServerResolver(Uri uri) : IServerResolver
{
    public Task<Uri> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default) => Task.FromResult(uri);
}

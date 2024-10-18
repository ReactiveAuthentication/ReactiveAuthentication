// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public interface IServerResolver
{
    Task<Uri> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

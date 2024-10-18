// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class UriAsKeyOptionsResolver<T>(IOptionsMonitor<T> options) : IOptionsResolver<T>
{
    Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage request, CancellationToken _) => Task.FromResult(options.Get(request.RequestUri.ToString()));
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class DefaultOptionsResolver<T>(IOptions<T> options) : IOptionsResolver<T> where T : class
{
    Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage _, CancellationToken __) => Task.FromResult(options.Value);
}

// This file is licensed to you under the MIT License.

using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public class DefaultOptionsResolver<T>(IOptions<T> options) : IOptionsResolver<T> where T : class
{
    Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage _, CancellationToken __) => Task.FromResult(options.Value);
}

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public interface IServerResolver
{
    Task<Uri> ResolveAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

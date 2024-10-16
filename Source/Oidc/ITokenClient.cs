using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Oidc;

public interface ITokenClient
{
    Task<TokenResponse?> GenerateTokenAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}

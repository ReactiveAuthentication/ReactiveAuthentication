using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OAuth;

public class ConfiguredCredentialsResolver(IOptionsResolver<CredentialResolverOptions> optionsResolver) : ICredentialsResolver
{
    async Task<Credentials> ICredentialsResolver.ResolveAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var options = await optionsResolver.ResolveAsync(request, ct).ConfigureAwait(false);

        return new Credentials(options.ClientId, options.ClientSecret);
    }
}

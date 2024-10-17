// This file is licensed to you under the MIT License.

using Microsoft.Extensions.Options;

namespace OAuth.Tests;

[TestClass]
public class ConfiguredCredentialsResolverTest
{
    [TestMethod("Produces credentials from options")]
    public async Task FromOptions()
    {
        var options = new CredentialResolverOptions { ClientId = Guid.NewGuid().ToString(), ClientSecret = Guid.NewGuid().ToString() };
        var wrapper = Options.Create(options);
        var optionsResolver = new DefaultOptionsResolver<CredentialResolverOptions>(wrapper);
        var resolver = new ConfiguredCredentialsResolver(optionsResolver) as ICredentialsResolver;

        var credentials = await resolver.ResolveAsync(default!);
        credentials.Should().BeEquivalentTo(options);
    }
}

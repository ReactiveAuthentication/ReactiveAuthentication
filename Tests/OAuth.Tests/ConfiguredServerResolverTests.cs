// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public class ConfiguredServerResolverTest
{
    [TestMethod]
    public async Task ResolveAsyncTest()
    {
        var options = new ServerResolverOptions { Uri = new Uri(Guid.NewGuid().ToString(), UriKind.Relative) };
        var wrapper = Options.Create(options);
        var optionsResolver = new DefaultOptionsResolver<ServerResolverOptions>(wrapper);
        var resolver = new ConfiguredServerResolver(optionsResolver) as IServerResolver;
        var request = Mock.Of<HttpRequestMessage>();

        var uri = await resolver.ResolveAsync(request);
        uri.Should().Be(options.Uri);
    }
}

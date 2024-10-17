// This file is licensed to you under the MIT License.

using Microsoft.Extensions.Options;

namespace OAuth.Tests;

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

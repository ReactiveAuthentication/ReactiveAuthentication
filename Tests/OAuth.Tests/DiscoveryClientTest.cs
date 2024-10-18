// Licensed under the MIT License. See LICENSE in the project root for license information.

using FluentAssertions.Equivalency;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public sealed class DiscoveryClientTest
{
    private static readonly string SomePath = $"{Guid.NewGuid()}/";
    private static readonly string OtherPath = $"{Guid.NewGuid()}/";
    private readonly Mock<IServerResolver> mockResolver = new();
    private readonly IMemoryCache cache = new MemoryCache(Options.Create(new MemoryCacheOptions()));

    [TestMethod("Retrieves discovery document")]
    public async Task Retrieves()
    {
        var response = await DiscoverFromFresh(SomePath, out var discoveryFromServer);

        response.Should().BeEquivalentTo(discoveryFromServer, Translate, "the client retrieves a discovery document based on the server resolver");
    }

    [TestMethod("Caches discovery result")]
    public async Task Caches()
    {
        await DiscoverFromFresh(SomePath, out var firstDiscoveryFromServer);
        var secondResponse = await DiscoverFromFresh(SomePath, out var _);

        secondResponse.Should().BeEquivalentTo(firstDiscoveryFromServer, Translate, "there was already a cached response for that path");
    }

    [TestMethod("Cache depends on server URI")]
    public async Task Distinguishes()
    {
        await DiscoverFromFresh(SomePath, out var _);
        var secondResponse = await DiscoverFromFresh(OtherPath, out var secondDiscoveryFromServer);

        secondResponse.Should().BeEquivalentTo(secondDiscoveryFromServer, Translate, "there was no cached response yet for that path");
    }

    [TestMethod("Cache expiry is configurable")]
    public async Task Expires()
    {
        await DiscoverFromFresh(SomePath, out var _);
        await Task.Delay(TimeSpan.FromSeconds(2));
        var secondResponse = await DiscoverFromFresh(SomePath, out var secondDiscoveryFromServer);

        secondResponse.Should().BeEquivalentTo(secondDiscoveryFromServer, Translate, "cache has already expired");
    }

    private Task<OpenIdConnectConfiguration?> DiscoverFromFresh(string path, out DiscoDoc mockResponse)
    {
        var request = Mock.Of<HttpRequestMessage>();
        mockResponse = new DiscoDoc();
        mockResolver
            .Setup(resolver => resolver.ResolveAsync(request, default))
            .Returns(Task.FromResult(new Uri(new Uri("https://example.com"), path)));

        var discovery = new DiscoveryClient(new HttpClient(new HttpMessageHandlerMock(mockResponse)), mockResolver.Object, cache, Options.Create(new DiscoveryClientOptions { CacheTimeout = TimeSpan.FromSeconds(1) })) as IDiscoveryClient;
        return discovery.DiscoveryAsync(request);
    }

    private static EquivalencyAssertionOptions<DiscoDoc> Translate(EquivalencyAssertionOptions<DiscoDoc> options) => options
                .WithMapping<OpenIdConnectConfiguration>(mock => mock.authorization_endpoint, disco => disco.AuthorizationEndpoint)
                .WithMapping<OpenIdConnectConfiguration>(mock => mock.token_endpoint, disco => disco.TokenEndpoint);

    private class HttpMessageHandlerMock(DiscoDoc response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(
            new HttpResponseMessage() { Content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(response)) });
    }
    [SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "Used for serialization")]
    private record DiscoDoc(string authorization_endpoint, string token_endpoint)
    {
        public DiscoDoc() : this(Guid.NewGuid().ToString(), Guid.NewGuid().ToString()) { }
    }
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Moq.Protected;
using ReactiveAuthentication.Handler;
using System.Text.Json;
using static ReactiveAuthentication.OAuth.AuthorizationCodeAuthenticationProvider;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public sealed class AuthorizationCodeAuthenticationProviderTest
{
    private readonly Uri exampleUri;
    private readonly Mock<IDiscoveryClient> mockDiscoveryClient = new();
    private readonly Mock<IScopeProvider> mockScopeProvider = new();
    private readonly HttpRequestMessage request = Mock.Of<HttpRequestMessage>();
    private readonly TokenResponse validTokenResponse;
    private readonly OpenIdConnectConfiguration configuration;
    private readonly string scope;
    private readonly IOptionsResolver<AuthorizationCodeOptions> optionsResolver;
    private readonly Mock<Func<Uri, Task<string>>> mockAuthorizationCallback = new();
    private readonly Mock<HttpMessageHandler> mockHttpHandler = new();
    private readonly Mock<Action<HttpRequestMessage, CancellationToken>> mockRequestCallback = new();
    private readonly IMemoryCache cache = new MemoryCache(Options.Create(new MemoryCacheOptions()));
    private readonly IAuthenticationProvider provider;

    public AuthorizationCodeAuthenticationProviderTest()
    {
        exampleUri = new Uri("http://example.com/");

        configuration = new()
        {
            AuthorizationEndpoint = new Uri(exampleUri, Guid.NewGuid().ToString()).ToString(),
            TokenEndpoint = new Uri(exampleUri, Guid.NewGuid().ToString()).ToString()
        };
        mockDiscoveryClient.Setup(client => client.DiscoveryAsync(request, default))
            .Returns(Task.FromResult(configuration)!);

        validTokenResponse = new(null!, Random(), Random());
        mockHttpHandler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback(mockRequestCallback.Object).Returns(Response(validTokenResponse));

        scope = Guid.NewGuid().ToString();
        mockScopeProvider.Setup(provider => provider.Matches(request)).Returns(true);
        mockScopeProvider.Setup(provider => provider.GetScopesAsync(request, default))
            .Returns(Task.FromResult<IEnumerable<string>>([scope]));

        var options = Options.Create(
            new AuthorizationCodeOptions()
            {
                ClientId = Random(),
                ClientSecret = Random(),
                RedirectUri = NewUri(),
                RedirectToAuthorizationCallback = mockAuthorizationCallback.Object
            });

        request.RequestUri = new Uri(NewUri());

        optionsResolver = new DefaultOptionsResolver<AuthorizationCodeOptions>(options);
        provider = new AuthorizationCodeAuthenticationProvider(new HttpClient(mockHttpHandler.Object), mockDiscoveryClient.Object, [mockScopeProvider.Object], cache, optionsResolver);
    }

    //[TestMethod("Matches all challenges")]
    //public async Task MatchesEverythingAsync()
    //{
    //    IAuthenticationProvider authenticationProvider = new AuthorizationCodeAuthenticationProvider(default!, default!, default!, default!, default!);
    //    var matches = await authenticationProvider.MatchesAsync(default!, default!);

    //    matches.Should().BeTrue("this provider ignores the challenge scheme");
    //}

    //[TestMethod("Obtains authorization server metadata")]
    //public async Task Discovers()
    //{
    //    var uris = new List<string>();
    //    mockAuthorizationCallback.Setup(f => f.Invoke(It.IsAny<Uri>()))
    //        .Callback((Uri uri) => uris.Add(uri.GetLeftPart(UriPartial.Path)))
    //        .Returns(Task.FromResult(It.IsAny<string>()));

    //    await provider.UpgradeAsync(request, default!);

    //    uris.Should().ContainSingle().Which.Should().Be(configuration.AuthorizationEndpoint, "this URI was discovered by this provider");
    //}

    //[TestMethod("Uses provided scopes to build authorization URL")]
    //public async Task Scopes()
    //{
    //    var queries = new List<string>();
    //    mockAuthorizationCallback.Setup(f => f.Invoke(It.IsAny<Uri>()))
    //        .Callback((Uri uri) => queries.Add(uri.Query))
    //        .Returns(Task.FromResult(It.IsAny<string>()));

    //    await provider.UpgradeAsync(request, default!);

    //    queries.Should().ContainSingle().Which.Should().Contain($"scope={scope}", "scope was provided to build query parameter string");
    //}

    //[TestMethod("Fails to add Authorization header")]
    //public async Task Fails()
    //{
    //    var errorResponse = new TokenResponse(Random(), null!, null!);
    //    var errorHttpHandler = new Mock<HttpMessageHandler>();

    //    errorHttpHandler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
    //        .Callback(mockRequestCallback.Object).Returns(Response(errorResponse));
    //    IAuthenticationProvider failureProvider = new AuthorizationCodeAuthenticationProvider(new HttpClient(errorHttpHandler.Object), mockDiscoveryClient.Object, [mockScopeProvider.Object], cache, optionsResolver);

    //    var upgrading = async () => await failureProvider.UpgradeAsync(request, default!);

    //    await upgrading.Should().ThrowExactlyAsync<Exception>().WithMessage(errorResponse.Error.ToString(), "token response returned this error");
    //}

    //[TestMethod("Adds Authorization header")]
    //public async Task Upgrades()
    //{
    //    var header = new AuthenticationHeaderValue(validTokenResponse.TokenType, validTokenResponse.AccessToken);
    //    await provider.UpgradeAsync(request, default!);

    //    request.Headers.Authorization.Should().Be(header, "this provider adds Authorization header based on token type and access token");
    //}

    private string Random() => Guid.NewGuid().ToString();

    private string NewUri() => new Uri(exampleUri, Random()).ToString();

    private Task<HttpResponseMessage> Response<T>(T payload) => Task.FromResult(new HttpResponseMessage() { Content = new StringContent(JsonSerializer.Serialize<T>(payload, new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })) });
}

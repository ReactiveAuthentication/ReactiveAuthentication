// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Moq.Protected;
using ReactiveAuthentication.Handler;
using System.Text.Json;
using static ReactiveAuthentication.OAuth.DeviceCodeAuthenticationProvider;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public sealed class ClientCredentialsAuthenticationProviderTest
{
    private readonly Uri exampleUri;
    private readonly Mock<IDiscoveryClient> mockDiscoveryClient = new();
    private readonly Mock<ICredentialsResolver> mockCredentialResolver = new();
    private readonly Mock<IScopeProvider> mockScopeProvider = new();
    private readonly Mock<IOptions<AuthorizationCodeOptions>> mockOptions = new();
    private readonly HttpRequestMessage request = Mock.Of<HttpRequestMessage>();
    private readonly TokenResponse validTokenResponse;
    private readonly OpenIdConnectConfiguration configuration;
    private readonly string scope;
    private readonly Mock<Func<Uri, Task<string>>> mockAuthorizationCallback = new();
    private readonly Credentials credentials;
    private readonly Mock<HttpMessageHandler> mockHttpHandler = new();
    private readonly Mock<Action<HttpRequestMessage, CancellationToken>> mockRequestCallback = new();
    private readonly IAuthenticationProvider provider;

    public ClientCredentialsAuthenticationProviderTest()
    {
        exampleUri = new Uri("http://example.com/");

        configuration = new()
        {
            AuthorizationEndpoint = NewUri(),
            TokenEndpoint = NewUri()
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

        credentials = new Credentials(Random(), Random());
        mockCredentialResolver.Setup(resolver => resolver.ResolveAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(credentials));

        provider = new ClientCredentialsAuthenticationProvider(new HttpClient(mockHttpHandler.Object), mockDiscoveryClient.Object, mockCredentialResolver.Object, [mockScopeProvider.Object]);
    }

    //[TestMethod("Matches all challenges")]
    //public async Task MatchesEverythingAsync()
    //{
    //    IAuthenticationProvider authenticationProvider = new AuthorizationCodeAuthenticationProvider(default!, default!, default!, default!, default!);
    //    var matches = await authenticationProvider.MatchesAsync(default!, default!);

    //    matches.Should().BeTrue("this provider ignores the challenge scheme");
    //}

    //[TestMethod("Uses provided scopes to requst access token")]
    //public async Task Scopes()
    //{
    //    string payload = default!;

    //    mockRequestCallback.Setup(f => f.Invoke(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
    //        .Callback(async (HttpRequestMessage request, CancellationToken ct) => payload = await request.Content!.ReadAsStringAsync());

    //    await provider.UpgradeAsync(request, default!);

    //    payload.Should().Contain($"scope={scope}", "scope was provided to build access token request payload");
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

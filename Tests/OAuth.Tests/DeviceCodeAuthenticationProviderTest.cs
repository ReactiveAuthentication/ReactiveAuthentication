// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Moq.Protected;
using ReactiveAuthentication.Handler;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Nodes;
using static ReactiveAuthentication.OAuth.AuthorizationCodeAuthenticationProvider;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public sealed class DeviceCodeAuthenticationProviderTest
{
    private readonly Uri exampleUri;
    private readonly Mock<IDiscoveryClient> mockDiscoveryClient = new();
    private readonly Mock<IScopeProvider> mockScopeProvider = new();
    private readonly HttpRequestMessage request = Mock.Of<HttpRequestMessage>();
    private readonly DeviceAuthorizationResponse deviceAuthorizationResponse;
    private readonly TokenResponse validTokenResponse;
    private readonly OpenIdConnectConfiguration configuration;
    private readonly string scope;
    private readonly IOptionsResolver<DeviceCodeOptions> optionsResolver;
    private readonly Mock<Action<string, string>> mockAuthorizationCallback = new();
    private readonly Mock<HttpMessageHandler> mockHttpHandler = new();
    private readonly Mock<Action<HttpRequestMessage, CancellationToken>> mockRequestCallback = new();
    private readonly IAuthenticationProvider provider;

    public DeviceCodeAuthenticationProviderTest()
    {
        exampleUri = new Uri("http://example.com/");

        var json = new JsonObject()
        {
            [OpenIdProviderMetadataNames.AuthorizationEndpoint] = NewUri(),
            [OpenIdProviderMetadataNames.TokenEndpoint] = NewUri(),
            [OpenIdProviderMetadataNames.DeviceAuthorizationEndpoint] = NewUri()
        };
        configuration = new OpenIdConnectConfiguration(json.ToJsonString());
        mockDiscoveryClient.Setup(client => client.DiscoveryAsync(request, default))
            .Returns(Task.FromResult(configuration)!);

        deviceAuthorizationResponse = new(Random(), Random(), NewUri(), null!, NewUri(), null!, 1, 1, null!, null!, null!);
        mockHttpHandler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.Is(IsDeviceCodeRequest()), ItExpr.IsAny<CancellationToken>())
            .Callback(mockRequestCallback.Object).Returns(Response(deviceAuthorizationResponse));
        validTokenResponse = new(null!, Random(), Random());
        mockHttpHandler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.Is(IsTokenRequest()), ItExpr.IsAny<CancellationToken>())
            .Callback(mockRequestCallback.Object).Returns(Response(validTokenResponse));

        scope = Random();
        mockScopeProvider.Setup(provider => provider.Matches(request)).Returns(true);
        mockScopeProvider.Setup(provider => provider.GetScopesAsync(request, default))
            .Returns(Task.FromResult<IEnumerable<string>>([scope]));

        var options = Options.Create(
            new DeviceCodeOptions()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientSecret = Guid.NewGuid().ToString(),
                RedirectToAuthorizationCallback = mockAuthorizationCallback.Object
            });

        optionsResolver = new DefaultOptionsResolver<DeviceCodeOptions>(options);
        provider = new DeviceCodeAuthenticationProvider(new HttpClient(mockHttpHandler.Object), mockDiscoveryClient.Object, [mockScopeProvider.Object], optionsResolver);
    }

    //[TestMethod("Matches all challenges")]
    //public async Task MatchesEverythingAsync()
    //{
    //    IAuthenticationProvider authenticationProvider = new DeviceCodeAuthenticationProvider(default!, default!, default!, default!);
    //    var matches = await authenticationProvider.MatchesAsync(default!, default!);

    //    matches.Should().BeTrue("this provider ignores the challenge scheme");
    //}

    //[TestMethod("Uses device authorization URL to obtain device code")]
    //public async Task DiscoversDeviceAuthorizationUrl()
    //{
    //    HttpRequestMessage codeRequest = default!;

    //    mockRequestCallback.Setup(f => f.Invoke(It.Is(IsDeviceCodeRequest()), It.IsAny<CancellationToken>()))
    //        .Callback((HttpRequestMessage request, CancellationToken ct) => codeRequest = request);

    //    await provider.UpgradeAsync(request, default!);

    //    codeRequest.RequestUri.Should().NotBeNull("this URI was discovered by this provider");
    //}

    //[TestMethod("Uses provided scopes for device authorization request")]
    //public async Task Scopes()
    //{
    //    string payload = default!;

    //    mockRequestCallback.Setup(f => f.Invoke(It.Is(IsDeviceCodeRequest()), It.IsAny<CancellationToken>()))
    //        .Callback(async (HttpRequestMessage request, CancellationToken ct) => payload = await request.Content!.ReadAsStringAsync());

    //    await provider.UpgradeAsync(request, default!);

    //    payload.Should().Contain($"scope={scope}", "scope was provided to build query parameter string");
    //}

    //[TestMethod("Uses token URL to obtain token response")]
    //public async Task DiscoversTokenUrl()
    //{
    //    HttpRequestMessage tokenRequest = default!;

    //    mockRequestCallback.Setup(f => f.Invoke(It.Is(IsTokenRequest()), It.IsAny<CancellationToken>()))
    //        .Callback((HttpRequestMessage request, CancellationToken ct) => tokenRequest = request);

    //    await provider.UpgradeAsync(request, default!);

    //    tokenRequest.RequestUri.Should().NotBeNull("this URI were discovered by this provider");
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

    private Expression<Func<HttpRequestMessage, bool>> IsTokenRequest() => r => r.RequestUri!.ToString().Equals(configuration.TokenEndpoint);

    private Expression<Func<HttpRequestMessage, bool>> IsDeviceCodeRequest() => r => r.RequestUri!.ToString().Equals(configuration.DeviceAuthorizationEndpoint);

}

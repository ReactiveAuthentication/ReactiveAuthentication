// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Moq.Protected;
using System.Linq.Expressions;
using System.Net;

namespace ReactiveAuthentication.Handler.Tests;

[TestClass]
public class ReactiveAuthenticationHandlerTest
{
    private const string sendAsync = "SendAsync";

    private static HttpRequestMessage AnyRequest => It.IsAny<HttpRequestMessage>();
    private static CancellationToken AnyCT => It.IsAny<CancellationToken>();
    private static HttpResponseMessage AnyResponse => It.IsAny<HttpResponseMessage>();
    private static Challenge AnyChallenge => It.IsAny<Challenge>();

    [TestMethod("Requires authentication providers")]
    public void RequiresAuthenticators()
    {
        var constructor = () => new ReactiveAuthenticationHandler(null!, [], [], default);
        constructor.Should().Throw<ArgumentNullException>("authenticators are required").WithMessage("*authenticationProviders*");
    }

    [TestMethod("Requires challenge extractors")]
    public void RequiresExtractors()
    {
        var constructor = () => new ReactiveAuthenticationHandler([], null!, [], default);
        constructor.Should().Throw<ArgumentNullException>("challengeExtractors are required").WithMessage("*challengeResolvers*");
    }

    [TestMethod("Requires request cache key providers")]
    public void RequiresKeys()
    {
        var constructor = () => new ReactiveAuthenticationHandler([], [], null!, default);
        constructor.Should().Throw<ArgumentNullException>("cacheKeyProviders are required").WithMessage("*cacheKeyProviders*");
    }

    [TestMethod("Sends unauthenticated request when no challenge extractor exists")]
    public async Task ExtractorsNone()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var handler = new ReactiveAuthenticationHandler([], [], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        response.Should().BeSameAs(responseOfOriginal, "no challenge extractors exist, and requests can only be upgraded with a challenge");
        innerHandler.Protected().Verify(sendAsync, Times.Once(), originalRequest, ItExpr.IsAny<CancellationToken>());
    }

    [TestMethod("Sends unauthenticated request when no challenge extractor matches")]
    public async Task ExtractorNoMatch()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var extractor = Extractor(matches: false);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        response.Should().BeSameAs(responseOfOriginal, "no challenge extractors match, and requests can only be upgraded with a challenge");
        innerHandler.Protected().Verify(sendAsync, Times.Once(), originalRequest, ItExpr.IsAny<CancellationToken>());
        extractor.Verify(e => e.MatchesAsync(originalRequest, AnyCT), Times.Once());
        extractor.Verify(e => e.ExtractPreemptiveAsync(originalRequest, AnyCT), Times.Never());
    }

    [TestMethod("Extracts challenge reactively if preemptive returned nothing")]
    public async Task ChallengeReactiveFallback()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var extractor = Extractor(matches: true, preemptiveResult: null, reactivetiveResult: null);
        var authenticator = Authenticator(matches: false);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        extractor.Verify(e => e.ExtractPreemptiveAsync(originalRequest, AnyCT), Times.Once());
        extractor.Verify(e => e.ExtractReactiveAsync(responseOfOriginal, AnyCT), Times.Once());
        authenticator.Verify(a => a.MatchesAsync(AnyRequest, AnyChallenge, AnyCT), Times.Never());
    }

    [TestMethod("Reactive challenge is used to authenticate")]
    public async Task ReactiveChallengeAuthenticated()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: null, reactivetiveResult: challenge);
        var authenticator = Authenticator(matches: false);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        authenticator.Verify(e => e.MatchesAsync(AnyRequest, challenge, AnyCT), Times.Once());
    }

    [TestMethod("Does not extract reactive if preemptive returned a challenge")]
    public async Task PreemptiveTrumpsReactive()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: challenge, reactivetiveResult: null);
        var authenticator = Authenticator(matches: false);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        extractor.Verify(e => e.ExtractReactiveAsync(AnyResponse, AnyCT), Times.Never());
        authenticator.Verify(e => e.MatchesAsync(AnyRequest, challenge, AnyCT), Times.Once());
    }

    [TestMethod("Sends unauthenticated request when no authenticator exists")]
    public async Task ChallengeButNoAuthenticator()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: challenge);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        response.Should().BeSameAs(responseOfOriginal, "no authenticators exist");
        innerHandler.Protected().Verify(sendAsync, Times.Once(), originalRequest, ItExpr.IsAny<CancellationToken>());
    }

    [TestMethod("Upgrade not invoked on non-matching authentication provider")]
    public async Task AuthenticatorNoMatch()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: challenge);
        var authenticator = Authenticator(matches: false);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        await Send(handler, originalRequest, responseOfOriginal);

        authenticator.Verify(provider => provider.UpgradeAsync(AnyRequest, AnyChallenge, AnyCT), Times.Never());
    }

    [TestMethod("Upgrade invoked for matching authentication provider")]
    public async Task AuthenticatorMatch()
    {
        var originalRequest = Request();
        var upgradedRequest = Request();
        var responseOfOriginal = Response();
        var responseOfUpgraded = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: challenge);
        var authenticator = Authenticator(matches: true, upgraded: upgradedRequest, isOk: true);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler,
            (originalRequest, responseOfOriginal),
            (upgradedRequest, responseOfUpgraded));

        response.Should().BeSameAs(responseOfUpgraded);
        authenticator.Verify(provider => provider.UpgradeAsync(AnyRequest, challenge, AnyCT), Times.Once());
        authenticator.Verify(provider => provider.IsOkAsync(AnyResponse, AnyCT), Times.Once());
        innerHandler.Protected().Verify(sendAsync, Times.Never(), ItExpr.Is(EqualTo(originalRequest)), ItExpr.IsAny<CancellationToken>());
        innerHandler.Protected().Verify(sendAsync, Times.Exactly(1), ItExpr.Is(EqualTo(upgradedRequest)), ItExpr.IsAny<CancellationToken>());
    }

    [TestMethod("Failed response of upgraded request is discarded")]
    public async Task FailedUpgradedDiscarded()
    {
        var originalRequest = Request();
        var upgradedRequest = Request();
        var responseOfOriginal = Response();
        var challenge = new Challenge();
        var extractor = Extractor(matches: true, preemptiveResult: challenge);
        var authenticator = Authenticator(matches: true, upgraded: upgradedRequest, isOk: false);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        await Send(handler, out var innerHandler, originalRequest, responseOfOriginal);

        innerHandler.Protected().Verify(sendAsync, Times.Once(), originalRequest, ItExpr.IsAny<CancellationToken>());
    }

    private static Expression<Func<HttpRequestMessage, bool>> EqualTo(HttpRequestMessage original) => request =>
        request.RequestUri == original.RequestUri
        && true; // TODO








    //[TestMethod("Cache is ignored when no cache key providers")]
    public async Task CacheNoKey()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: false);
        var handler = new ReactiveAuthenticationHandler([], [], [], cache.Object);

        await Send(handler, originalRequest, responseOfOriginal);

        cache.VerifyNoOtherCalls();
    }

    //[TestMethod("Cache is ignored when no cache key provider matches")]
    public async Task CacheNoMatch()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: false);
        var keyProvider = Key(matches: false);
        var handler = new ReactiveAuthenticationHandler([], [], [keyProvider.Object], cache.Object);

        await Send(handler, originalRequest, responseOfOriginal);

        cache.VerifyNoOtherCalls();
    }

    //[TestMethod("Cache is ignored when cache key provider matches but returns null")]
    public async Task CacheNullKey()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: false);
        var keyProvider = Key(matches: true, result: null);
        var handler = new ReactiveAuthenticationHandler([], [], [keyProvider.Object], cache.Object);

        await Send(handler, originalRequest, responseOfOriginal);

        cache.VerifyNoOtherCalls();
    }

    //[TestMethod("Challenge extractors are ignored when there is a cache hit")]
    public async Task CacheHit()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: true);
        var keyProvider = Key(matches: true, result: new object());
        var extractor = Extractor(matches: true);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [keyProvider.Object], cache.Object);

        await Send(handler, originalRequest, responseOfOriginal);

        cache.Verify(c => c.Get(It.IsAny<object>()), Times.Once());
        extractor.Verify(e => e.MatchesAsync(AnyRequest, AnyCT), Times.Never());
    }

    [TestMethod("Challenge extractors are invoked when there is a cache miss")]
    public async Task CacheMiss()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: false);
        var keyProvider = Key(matches: true, result: new object());
        var extractor = Extractor(matches: true);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [keyProvider.Object], cache.Object);

        await Send(handler, originalRequest, responseOfOriginal);

        extractor.Verify(e => e.MatchesAsync(originalRequest, AnyCT), Times.Once());
    }

















    [TestMethod("OK upgraded request response is returned")]
    public async Task Upgrade()
    {
        var originalRequest = Request();
        var upgradedRequest = Request();
        var responseOfOriginal = Response();
        var responseOfupgradedRequest = Response();
        var extractor = Extractor(matches: true, preemptiveResult: new Challenge());
        var authenticator = Authenticator(matches: true, upgraded: upgradedRequest, isOk: true);
        var handler = new ReactiveAuthenticationHandler([authenticator.Object], [extractor.Object], [], default);

        var response = await Send(handler, out var innerHandler, (originalRequest, responseOfOriginal), (upgradedRequest, responseOfupgradedRequest));

        response.Should().BeSameAs(responseOfupgradedRequest);
        authenticator.Verify(provider => provider.UpgradeAsync(AnyRequest, AnyChallenge, AnyCT), Times.Once());
        authenticator.Verify(provider => provider.IsOkAsync(responseOfupgradedRequest, AnyCT), Times.Once());
        innerHandler.Protected().Verify(sendAsync, Times.Once(), ItExpr.Is(EqualTo(upgradedRequest)), ItExpr.IsAny<CancellationToken>());
        innerHandler.Protected().Verify(sendAsync, Times.Never(), ItExpr.Is(EqualTo(originalRequest)), ItExpr.IsAny<CancellationToken>());
    }

    [TestMethod("Cache hit type mismatch propagates an invalid cast")]
    public async Task CacheHitTypeMismatch()
    {
        var originalRequest = Request();
        var responseOfOriginal = Response();
        var cache = Cache(hit: true, existing: "Not a ChallengeResult");
        var keyProvider = Key(matches: true, result: new object());
        var extractor = Extractor(matches: true);
        var handler = new ReactiveAuthenticationHandler([], [extractor.Object], [keyProvider.Object], cache.Object);

        var send = () => Send(handler, originalRequest, responseOfOriginal);
        await send.Should().ThrowAsync<InvalidCastException>();
    }

    private static HttpRequestMessage Request() => new() { RequestUri = new Uri("aa:" + Guid.NewGuid()) };

    private static HttpResponseMessage Response(HttpStatusCode status = HttpStatusCode.OK) => new(status);

    private static Task<HttpResponseMessage> Send(DelegatingHandler handler, HttpRequestMessage request, HttpResponseMessage response) => Send(handler, out var _, request, response);

    private static Task<HttpResponseMessage> Send(DelegatingHandler handler, out Mock<DelegatingHandler> innerHandler, HttpRequestMessage request, HttpResponseMessage response) => Send(handler, out innerHandler, [(request, response)]);

    private static Task<HttpResponseMessage> Send(DelegatingHandler handler, out Mock<DelegatingHandler> innerHandler, params (HttpRequestMessage Request, HttpResponseMessage Response)[] data)
    {
        innerHandler = new Mock<DelegatingHandler>();
        handler.InnerHandler = innerHandler.Object;

        foreach (var (request, response) in data)
        {
            innerHandler.Protected().Setup<Task<HttpResponseMessage>>(sendAsync, ItExpr.Is(EqualTo(request)), ItExpr.IsAny<CancellationToken>()).ReturnsAsync(response);
        }

        return new HttpClient(handler).SendAsync(data.First().Request);
    }

    private static Mock<IChallengeResolver> Extractor(bool matches, Challenge? preemptiveResult = default, Challenge? reactivetiveResult = default)
    {
        var extractor = new Mock<IChallengeResolver>();

        extractor.Setup(ex => ex.MatchesAsync(AnyRequest, AnyCT)).ReturnsAsync(matches);
        extractor.Setup(ex => ex.ExtractPreemptiveAsync(AnyRequest, AnyCT)).ReturnsAsync(preemptiveResult!);
        extractor.Setup(ex => ex.ExtractReactiveAsync(AnyResponse, AnyCT)).ReturnsAsync(reactivetiveResult!);

        return extractor;
    }

    private static Mock<IRequestCacheKeyProvider> Key(bool matches = default, object? result = default)
    {
        var provider = new Mock<IRequestCacheKeyProvider>();

        provider.Setup(p => p.MatchesAsync(AnyRequest, AnyCT)).ReturnsAsync(matches);
        provider.Setup(p => p.CalculateAsync(AnyRequest, AnyCT)).ReturnsAsync(result!);

        return provider;
    }

    private static Mock<IMemoryCache> Cache(bool hit, object? existing = default)
    {
        var cache = new Mock<IMemoryCache>();

        cache.Setup(c => c.TryGetValue(It.IsAny<object>(), out existing)).Returns(hit);
        cache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(Mock.Of<ICacheEntry>());

        return cache;
    }

    private static Mock<IAuthenticationProvider> Authenticator(bool matches, HttpRequestMessage? upgraded = default, bool isOk = default)
    {
        var provider = new Mock<IAuthenticationProvider>();

        provider.Setup(p => p.MatchesAsync(AnyRequest, AnyChallenge, AnyCT)).ReturnsAsync(matches);
        provider.Setup(p => p.UpgradeAsync(AnyRequest, AnyChallenge, AnyCT)).Callback((HttpRequestMessage r, Challenge c, CancellationToken ct) =>
        {
            Console.WriteLine(r.RequestUri);
            r.RequestUri = upgraded.RequestUri;
        }).Returns(() => Task.CompletedTask);
        provider.Setup(p => p.IsOkAsync(AnyResponse, AnyCT)).ReturnsAsync(isOk);

        return provider;
    }

    private static Mock<IAuthenticationProvider> Authenticator(Challenge challenge, bool isOk = default, HttpRequestMessage? upgraded = default)
    {
        var provider = new Mock<IAuthenticationProvider>();

        provider.Setup(p => p.MatchesAsync(AnyRequest, challenge, AnyCT)).ReturnsAsync(true);
        provider.Setup(p => p.UpgradeAsync(AnyRequest, challenge, AnyCT)).Callback((HttpRequestMessage r, Challenge c, CancellationToken ct) => r.RequestUri = upgraded.RequestUri).Returns(() => Task.CompletedTask);
        provider.Setup(p => p.IsOkAsync(AnyResponse, AnyCT)).ReturnsAsync(isOk);

        return provider;
    }
}

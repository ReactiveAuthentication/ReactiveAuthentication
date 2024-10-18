// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Http.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Management.Automation;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;

namespace OneDrivePowershellProvider;

public class OneDriveDriveInfo : PSDriveInfo
{
    public GraphServiceClient Client { get; }

    public string DriveId { get; }

    public OneDriveDriveInfo(PSDriveInfo driveInfo, string oidcUri, string clientId, SecureString clientSecret, Uri redirectUri) : base(driveInfo)
    {
        var configServerResolver = Options.Create(new ServerResolverOptions { Uri = new Uri(oidcUri) });
        var cache = new MemoryCache(Options.Create(new MemoryCacheOptions()));
        var optionsResolver = new DefaultOptionsResolver<ServerResolverOptions>(configServerResolver);
        var discoveryClient = new DiscoveryClient(new HttpClient(), new ConfiguredServerResolver(optionsResolver), cache, Options.Create(new DiscoveryClientOptions()));

        var ptr = Marshal.SecureStringToCoTaskMemUnicode(clientSecret);
        var plainClientSecret = Marshal.PtrToStringUni(ptr);
        Marshal.ZeroFreeCoTaskMemUnicode(ptr);

        var options = new AuthorizationCodeOptions()
        {
            ClientId = clientId,
            ClientSecret = plainClientSecret,
            RedirectUri = redirectUri.ToString()
        };
        AuthorizationCodeOptions.ConfigureWithConsole(options);
        var authCodeOptions = Options.Create(options);
        var scopeProvider = new ConfiguredScopeProvider(new HardcodedOptionsResolver<ScopeProviderOptions>(new ScopeProviderOptions { Scopes = ["Files.ReadWrite.All"] }));
        var authCodeOptionsResolver = new DefaultOptionsResolver<AuthorizationCodeOptions>(authCodeOptions);
        var authenticationProvider = new AuthorizationCodeAuthenticationProvider(new HttpClient(), discoveryClient, [scopeProvider], cache, authCodeOptionsResolver);
        var challengeResolver = new DefaultChallengeResolver();

        var reactiveAuthLogger = LoggerFactory.Create(x => x.AddConsole()).CreateLogger<ReactiveAuthenticationHandler>();
        var reactiveAuthenticationHandler = new ReactiveAuthenticationHandler([authenticationProvider], [challengeResolver], [], null, reactiveAuthLogger);
        var httpLogger = new LoggerFactory().CreateLogger("OneDriveClient");
        var loggingHandler = new LoggingHttpMessageHandler(httpLogger)
        {
            InnerHandler = new HttpClientHandler()
        };
        reactiveAuthenticationHandler.InnerHandler = loggingHandler;

        HttpClient.DefaultProxy = new WebProxy("127.0.0.1", 8888);

        Client = new GraphServiceClient(new HttpClient(reactiveAuthenticationHandler));
        DriveId = Client.Me.Drive.GetAsync().Result?.Id;
    }
}

class HardcodedOptionsResolver<T>(T options) : IOptionsResolver<T>
{
    async Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage request, CancellationToken ct) => options;
}

class DefaultChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage _, CancellationToken __) => true;

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

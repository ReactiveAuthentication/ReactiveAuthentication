// Licensed under the MIT License. See LICENSE in the project root for license information.

using DPoP;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Http.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Management.Automation;

namespace Powershell.Tests;

public partial class SolidProvider
{
    public class SolidDriveInfo : PSDriveInfo
    {
        public SolidDriveInfo(PSDriveInfo psDriveInfo, PSCredential credential, Uri oidcUri) : base(psDriveInfo)
        {
            var cache = new MemoryCache(Options.Create(new MemoryCacheOptions()));
            var oidcDiscoveryClient = new DiscoveryClient(new HttpClient(), new OidcServerResolver(oidcUri), cache, Options.Create(new DiscoveryClientOptions()));
            var oidcTokenClient = new Oidc.TokenClient(new HttpClient(), oidcDiscoveryClient, new OidcCredentialsResolver(credential), [new Es256SigningAlgorithm()]);
            var oidcAuthenticationProvider = new Oidc.AuthenticationProvider(oidcTokenClient, cache, Options.Create(new Oidc.AuthenticationProviderOptions()));
            //var umaClient = new UmaClient(CreateHttpClient());
            //var umaIdTokenClaimProvider = new UmaIdTokenClaimProvider(oidcTokenClient);
            //var umaAuthenticationProvider = new UmaAuthenticationProvider([umaIdTokenClaimProvider], umaClient);
            var reactiveAuthLogger = LoggerFactory.Create(x => x.AddConsole()).CreateLogger<ReactiveAuthenticationHandler>();
            //var reactiveAuthenticationHandler = new ReactiveAuthenticationHandler([oidcAuthenticationProvider], [], reactiveAuthLogger);
            var httpLogger = new LoggerFactory().CreateLogger("SolidClient");
            var loggingHandler = new LoggingHttpMessageHandler(httpLogger)
            {
                InnerHandler = new HttpClientHandler()
            };
            //reactiveAuthenticationHandler.InnerHandler = loggingHandler;

            //Client = new HttpClient(reactiveAuthenticationHandler);
        }

        public HttpClient Client { get; }
    }
}

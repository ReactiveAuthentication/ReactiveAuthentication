// Licensed under the MIT License. See LICENSE in the project root for license information.

using DPoP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Oidc;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net;
using Uma;
using VDS.RDF;

namespace Console.Tests;

[TestClass]
public class ConsoleTest
{
    private const string httpClientName = "ReactiveAuthentication";

    public HostApplicationBuilder Setup()
    {
        var hostBuilder = Host.CreateApplicationBuilder();
        hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.Test.json", true)
            .AddEnvironmentVariables();

        hostBuilder.Logging.AddConsole();

        hostBuilder.Services.AddOptions<CredentialResolverOptions>().BindConfiguration("Oidc");
        hostBuilder.Services.AddOptions<ServerResolverOptions>().BindConfiguration("Oidc");
        hostBuilder.Services.AddOptions<AuthenticationProviderOptions>().BindConfiguration("Oidc");

        hostBuilder.Services.AddSingleton<IOptionsResolver<ServerResolverOptions>, DefaultOptionsResolver<ServerResolverOptions>>();
        hostBuilder.Services.AddSingleton<IServerResolver, ConfiguredServerResolver>();
        hostBuilder.Services.AddSingleton<ICredentialsResolver, ConfiguredCredentialsResolver>();
        hostBuilder.Services.AddHttpClient<IDiscoveryClient, ReactiveAuthentication.OAuth.DiscoveryClient>(nameof(ReactiveAuthentication.OAuth.DiscoveryClient));
        hostBuilder.Services.AddHttpClient<Oidc.ITokenClient, Oidc.TokenClient>(nameof(Oidc.TokenClient));

        hostBuilder.Services.AddSingleton<IClaimTokenProvider, IdTokenClaimProvider>();
        hostBuilder.Services.AddHttpClient<Uma.TokenClient>(nameof(Uma.TokenClient));

        hostBuilder.Services.AddSingleton<ISigningAlgorithmProvider, Rs256SigningAlgorithm>();

        hostBuilder.Services.AddHttpClient<RegisterClient>();
        hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();
        hostBuilder.Services.AddHttpClient(httpClientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();

        hostBuilder.Services.AddMemoryCache();

        return hostBuilder;
    }

    [TestMethod("Fetch protected resource")]
    [DynamicData(nameof(GetProtectedResourceData))]
    public async Task GetProtectedResource(Type authProvider)
    {
        var hostBuilder = Setup();
        hostBuilder.Services.AddSingleton(typeof(IAuthenticationProvider), authProvider);
        var host = hostBuilder.Build();

        var response = await FetchStorageAsync(host);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static async Task<HttpResponseMessage> FetchStorageAsync(IHost host)
    {
        var config = host.Services.GetService<IConfiguration>();
        var storage = config.GetValue<string>("TEST_STORAGE_URI");
        var factory = host.Services.GetService<IHttpClientFactory>();
        var client = factory.CreateClient(httpClientName);
        var request = new HttpRequestMessage(HttpMethod.Get, storage);

        return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
    }

    public static IEnumerable<object[]> GetProtectedResourceData => [
        [typeof(Oidc.AuthenticationProvider)],
        [typeof(Uma.AuthenticationProvider)],
    ];

    [TestMethod("Parse response as Solid RDF")]
    public async Task ParseRdf()
    {
        var hostBuilder = Setup();
        hostBuilder.Services.AddSingleton<IAuthenticationProvider, Uma.AuthenticationProvider>();
        var host = hostBuilder.Build();

        var response = await FetchStorageAsync(host);

        var graph = await response.AsGraphAsync();
        var resources = graph.AsSolidContainer().AllResources;

        resources.Should().NotBeEmpty();
    }
}

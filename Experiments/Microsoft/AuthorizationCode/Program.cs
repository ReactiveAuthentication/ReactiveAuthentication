// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;

const string clientName = "reactive";

var hostBuilder = Host.CreateApplicationBuilder();
hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.Test.json");
hostBuilder.Configuration.AddUserSecrets<Program>();
hostBuilder.Services.AddOptions<ServerResolverOptions>().BindConfiguration(string.Empty);
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>().BindConfiguration(string.Empty).Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>().BindConfiguration(string.Empty);

hostBuilder.Services.AddLogging();
hostBuilder.Services.AddMemoryCache();

hostBuilder.Services.AddSingleton<IScopeProvider, ConfiguredScopeProvider>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ServerResolverOptions>, DefaultOptionsResolver<ServerResolverOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ScopeProviderOptions>, DefaultOptionsResolver<ScopeProviderOptions>>();
hostBuilder.Services.AddSingleton<IServerResolver, ConfiguredServerResolver>();
hostBuilder.Services.AddHttpClient<IDiscoveryClient, DiscoveryClient>(nameof(DiscoveryClient));
hostBuilder.Services.AddSingleton<IOptionsResolver<AuthorizationCodeOptions>, DefaultOptionsResolver<AuthorizationCodeOptions>>();
hostBuilder.Services.AddSingleton<IChallengeResolver, DefaultChallengeResolver>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, AuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();
hostBuilder.Services.AddHttpClient(clientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();
var host = hostBuilder.Build();

var factory = host.Services.GetService<IHttpClientFactory>();
var client = factory!.CreateClient(clientName);

var response = await client.GetAsync("https://graph.microsoft.com/v1.0/users");
var text = await response.Content.ReadAsStringAsync();
Console.WriteLine(text);

class DefaultChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage _, CancellationToken __) => true;

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using FacebookGraph;
using FacebookGraphAuthorizationCode;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;

const string clientName = "reactive";

var hostBuilder = Host.CreateApplicationBuilder();
hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.Test.json");
hostBuilder.Configuration.AddUserSecrets<Program>();
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>().BindConfiguration(string.Empty).Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>().BindConfiguration(string.Empty);

hostBuilder.Services.AddLogging();
hostBuilder.Services.AddMemoryCache();

hostBuilder.Services.AddSingleton<IScopeProvider, ConfiguredScopeProvider>();
hostBuilder.Services.AddSingleton<IDiscoveryClient, FacebookDicoveryClient>();
hostBuilder.Services.AddSingleton<IOptionsResolver<AuthorizationCodeOptions>, DefaultOptionsResolver<AuthorizationCodeOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ScopeProviderOptions>, DefaultOptionsResolver<ScopeProviderOptions>>();
hostBuilder.Services.AddSingleton<IChallengeResolver, DefaultChallengeResolver>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, FacebookAuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();
hostBuilder.Services.AddHttpClient(clientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();
var host = hostBuilder.Build();

var client = host.Services.GetService<IHttpClientFactory>()!.CreateClient(clientName);

var response = await client.GetAsync("https://graph.facebook.com/me");
var text = await response.Content.ReadAsStringAsync();
Console.WriteLine(text);

class DefaultChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage _, CancellationToken __) => true;

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

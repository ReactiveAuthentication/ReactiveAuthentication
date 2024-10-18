// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net;

const string clientName = "reactive";
HttpClient.DefaultProxy = new WebProxy("127.0.0.1", 8888);

var hostBuilder = Host.CreateApplicationBuilder();
hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.Test.json");
hostBuilder.Configuration.AddUserSecrets<Program>();
hostBuilder.Services.AddOptions<ServerResolverOptions>("https://graph.microsoft.com/v1.0/users").BindConfiguration("Users");
hostBuilder.Services.AddOptions<ServerResolverOptions>("https://graph.microsoft.com/v1.0/applications").BindConfiguration("Applications");
hostBuilder.Services.AddOptions<ServerResolverOptions>("https://graph.microsoft.com/v1.0/me/calendars").BindConfiguration("Calendars");
hostBuilder.Services.AddOptions<ScopeProviderOptions>().BindConfiguration(string.Empty);
hostBuilder.Services.AddOptions<CredentialResolverOptions>("https://graph.microsoft.com/v1.0/users").BindConfiguration("Users");
hostBuilder.Services.AddOptions<CredentialResolverOptions>("https://graph.microsoft.com/v1.0/applications").BindConfiguration("Applications");
hostBuilder.Services.AddOptions<DeviceCodeOptions>("https://graph.microsoft.com/v1.0/me/calendars").BindConfiguration("Calendars").Configure(DeviceCodeOptions.ConfigureWithConsole);

hostBuilder.Services.AddLogging();
hostBuilder.Services.AddMemoryCache();

hostBuilder.Services.AddSingleton<IScopeProvider, ConfiguredScopeProvider>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ServerResolverOptions>, UriAsKeyOptionsResolver<ServerResolverOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ScopeProviderOptions>, DefaultOptionsResolver<ScopeProviderOptions>>();
hostBuilder.Services.AddSingleton<IServerResolver, ConfiguredServerResolver>();
hostBuilder.Services.AddHttpClient<IDiscoveryClient, DiscoveryClient>(nameof(DiscoveryClient));
hostBuilder.Services.AddSingleton<ICredentialsResolver, ConfiguredCredentialsResolver>();
hostBuilder.Services.AddSingleton<IOptionsResolver<DeviceCodeOptions>, UriAsKeyOptionsResolver<DeviceCodeOptions>>();
hostBuilder.Services.AddSingleton<IChallengeResolver, DefaultChallengeResolver>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, CalendarsDeviceCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, UsersOrApplicationsClientCredentialsAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IOptionsResolver<CredentialResolverOptions>, UriAsKeyOptionsResolver<CredentialResolverOptions>>();
hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();
hostBuilder.Services.AddHttpClient(clientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();
var host = hostBuilder.Build();

var factory = host.Services.GetService<IHttpClientFactory>();
var client = factory!.CreateClient(clientName);

var usersResponse = await client.GetAsync("https://graph.microsoft.com/v1.0/users");
var usersText = await usersResponse.Content.ReadAsStringAsync();
Console.WriteLine(usersText);

var usersResponse2 = await client.GetAsync("https://graph.microsoft.com/v1.0/users");
var usersText2 = await usersResponse2.Content.ReadAsStringAsync();
Console.WriteLine(usersText2);

var applicationsResponse = await client.GetAsync("https://graph.microsoft.com/v1.0/applications");
var applicationsText = await applicationsResponse.Content.ReadAsStringAsync();
Console.WriteLine(applicationsText);

var calendarsResponse = await client.GetAsync("https://graph.microsoft.com/v1.0/me/calendars");
var calendarsText = await calendarsResponse.Content.ReadAsStringAsync();
Console.WriteLine(calendarsText);

var exampleResponse = await client.GetAsync("https://example.com");
var exampleText = await exampleResponse.Content.ReadAsStringAsync();
Console.WriteLine(exampleText);

class UsersOrApplicationsClientCredentialsAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, ICredentialsResolver credentialsResolver, IEnumerable<IScopeProvider> scopeProviders) : ClientCredentialsAuthenticationProvider(client, discoveryClient, credentialsResolver, scopeProviders)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) => request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/users") || request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/applications");

    public async override Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken _) => response.StatusCode != HttpStatusCode.Unauthorized;
}
class CalendarsDeviceCodeAuthenticationProvider(HttpClient client, IDiscoveryClient discoveryClient, IEnumerable<IScopeProvider> scopeProviders, IOptionsResolver<DeviceCodeOptions> optionsResolver) : DeviceCodeAuthenticationProvider(client, discoveryClient, scopeProviders, optionsResolver)
{
    public async override Task<bool> MatchesAsync(HttpRequestMessage request, Challenge _, CancellationToken __) => request.RequestUri == new Uri("https://graph.microsoft.com/v1.0/me/calendars");

    public async override Task<bool> IsOkAsync(HttpResponseMessage response, CancellationToken _) => response.StatusCode != HttpStatusCode.Unauthorized;
}

class DefaultChallengeResolver : IChallengeResolver
{
    async Task<bool> IChallengeResolver.MatchesAsync(HttpRequestMessage request, CancellationToken ct) => true;

    async Task<Challenge?> IChallengeResolver.ExtractPreemptiveAsync(HttpRequestMessage _, CancellationToken __) => new Challenge { Scheme = "Bearer" };

    async Task<Challenge?> IChallengeResolver.ExtractReactiveAsync(HttpResponseMessage _, CancellationToken __) => null;
}

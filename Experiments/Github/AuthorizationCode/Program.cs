// Licensed under the MIT License. See LICENSE in the project root for license information.

using Github;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net.Http.Headers;

const string clientName = "reactive";

var hostBuilder = Host.CreateApplicationBuilder();
hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.Test.json");
hostBuilder.Configuration.AddUserSecrets<Program>();
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>().BindConfiguration(string.Empty).Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>().BindConfiguration(string.Empty);

hostBuilder.Services.ConfigureHttpClientDefaults(builder => builder.ConfigureHttpClient(client => client.DefaultRequestHeaders.UserAgent.Add(ProductInfoHeaderValue.Parse("x/y"))));
hostBuilder.Services.AddLogging();
hostBuilder.Services.AddMemoryCache();

hostBuilder.Services.AddSingleton<IChallengeResolver, GithubChallengeResolver>();
hostBuilder.Services.AddSingleton<IScopeProvider, ConfiguredScopeProvider>();
hostBuilder.Services.AddSingleton<IDiscoveryClient, GithubDicoveryClient>();
hostBuilder.Services.AddSingleton<IOptionsResolver<AuthorizationCodeOptions>, DefaultOptionsResolver<AuthorizationCodeOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ScopeProviderOptions>, DefaultOptionsResolver<ScopeProviderOptions>>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, AuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();
hostBuilder.Services.AddHttpClient(clientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();
var host = hostBuilder.Build();

var client = host.Services.GetService<IHttpClientFactory>()!.CreateClient(clientName);

var response = await client.GetAsync("https://api.github.com/user");
var text = await response.Content.ReadAsStringAsync();
Console.WriteLine(text);

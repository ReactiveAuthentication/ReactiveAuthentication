// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveAuthentication.Handler;
using ReactiveAuthentication.OAuth;
using System.Net;
using System.Net.Http.Headers;

const string clientName = "reactive";
HttpClient.DefaultProxy = new WebProxy("127.0.0.1", 8888);

var hostBuilder = Host.CreateApplicationBuilder();

hostBuilder.Services.AddMemoryCache();
hostBuilder.Configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.Test.json");
hostBuilder.Configuration.AddUserSecrets<Program>();

// Facebook
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>("AuthorizationCode-https://graph.facebook.com/me").BindConfiguration("Facebook:AuthorizationCode").Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("AuthorizationCode-https://graph.facebook.com/me").BindConfiguration("Facebook");

hostBuilder.Services.AddOptions<DeviceCodeOptions>("DeviceCode-https://graph.facebook.com/me").BindConfiguration("Facebook:DeviceCode").Configure(DeviceCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("DeviceCode-https://graph.facebook.com/me").BindConfiguration("Facebook");

// Github
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>("AuthorizationCode-https://api.github.com/user").BindConfiguration("Github:AuthorizationCode").Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("AuthorizationCode-https://api.github.com/user").BindConfiguration("Github");

hostBuilder.Services.AddOptions<DeviceCodeOptions>("DeviceCode-https://api.github.com/user").BindConfiguration("Github:DeviceCode").Configure(DeviceCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("DeviceCode-https://api.github.com/user").BindConfiguration("Github");

// Google
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>("AuthorizationCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google:AuthorizationCode").Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("AuthorizationCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google");
hostBuilder.Services.AddOptions<ServerResolverOptions>("AuthorizationCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google");

hostBuilder.Services.AddOptions<DeviceCodeOptions>("DeviceCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google:DeviceCode").Configure(DeviceCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("DeviceCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google");
hostBuilder.Services.AddOptions<ServerResolverOptions>("DeviceCode-https://people.googleapis.com/v1/people/me?personFields=names").BindConfiguration("Google");

// Microsoft
hostBuilder.Services.AddOptions<AuthorizationCodeOptions>("AuthorizationCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:AuthorizationCode").Configure(AuthorizationCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<CredentialResolverOptions>("AuthorizationCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:AuthorizationCode");
hostBuilder.Services.AddOptions<ScopeProviderOptions>("AuthorizationCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:AuthorizationCode");
hostBuilder.Services.AddOptions<ServerResolverOptions>("AuthorizationCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft");

hostBuilder.Services.AddOptions<CredentialResolverOptions>("ClientCredentials-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:ClientCredentials");
hostBuilder.Services.AddOptions<ScopeProviderOptions>("ClientCredentials-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:ClientCredentials");
hostBuilder.Services.AddOptions<ServerResolverOptions>("ClientCredentials-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft");

hostBuilder.Services.AddOptions<DeviceCodeOptions>("DeviceCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:DeviceCode").Configure(DeviceCodeOptions.ConfigureWithConsole);
hostBuilder.Services.AddOptions<ScopeProviderOptions>("DeviceCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft:DeviceCode");
hostBuilder.Services.AddOptions<ServerResolverOptions>("DeviceCode-https://graph.microsoft.com/v1.0/users").BindConfiguration("Microsoft");

hostBuilder.Services.AddSingleton<IOptionsResolver<AuthorizationCodeOptions>, UriAndAuthenticatorOptionsResolver<AuthorizationCodeOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<DeviceCodeOptions>, UriAndAuthenticatorOptionsResolver<DeviceCodeOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<CredentialResolverOptions>, UriAndAuthenticatorOptionsResolver<CredentialResolverOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ScopeProviderOptions>, UriAndAuthenticatorOptionsResolver<ScopeProviderOptions>>();
hostBuilder.Services.AddSingleton<IOptionsResolver<ServerResolverOptions>, UriAndAuthenticatorOptionsResolver<ServerResolverOptions>>();

hostBuilder.Services.AddSingleton<IAuthenticationProvider, FacebookAuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, FacebookDeviceCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, GithubAuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, GithubDeviceCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, GoogleAuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, GoogleDeviceCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, MicrosoftAuthorizationCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, MicrosoftClientCredentialsAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IAuthenticationProvider, MicrosoftDeviceCodeAuthenticationProvider>();
hostBuilder.Services.AddSingleton<IChallengeResolver, DefaultChallengeResolver>();
hostBuilder.Services.AddSingleton<ICredentialsResolver, ConfiguredCredentialsResolver>();
hostBuilder.Services.AddSingleton<IScopeProvider, ConfiguredScopeProvider>();
hostBuilder.Services.AddSingleton<IServerResolver, ConfiguredServerResolver>();
hostBuilder.Services.AddTransient<ReactiveAuthenticationHandler>();

hostBuilder.Services.AddHttpClient<IDiscoveryClient, DiscoveryClient>(nameof(DiscoveryClient));
hostBuilder.Services.AddHttpClient(clientName).AddHttpMessageHandler<ReactiveAuthenticationHandler>();

using var host = hostBuilder.Build();

var factory = host.Services.GetRequiredService<IHttpClientFactory>();
using var client = factory.CreateClient(clientName);

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.facebook.com/me"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "AuthorizationCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.facebook.com/me"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "DeviceCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "AuthorizationCode");
    request.Headers.UserAgent.Add(ProductInfoHeaderValue.Parse("x/y"));
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "DeviceCode");
    request.Headers.UserAgent.Add(ProductInfoHeaderValue.Parse("x/y"));
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://people.googleapis.com/v1/people/me?personFields=names"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "AuthorizationCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://people.googleapis.com/v1/people/me?personFields=names"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "DeviceCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/users"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "AuthorizationCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/users"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "ClientCredentials");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

using (var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/users"))
{
    request.Options.Set(new HttpRequestOptionsKey<string>("Authenticator"), "DeviceCode");
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Console.WriteLine(text);
}

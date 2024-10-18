// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Options;
using ReactiveAuthentication.OAuth;

public class UriAndAuthenticatorOptionsResolver<T>(IOptionsMonitor<T> options) : IOptionsResolver<T>
{
    async Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage request, CancellationToken _) =>
        options.Get(CalculateKey(request));


    string CalculateKey(HttpRequestMessage request) =>
        request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator) ?
            $"{authenticator}-{request.RequestUri}" :
            request.RequestUri.ToString();
}

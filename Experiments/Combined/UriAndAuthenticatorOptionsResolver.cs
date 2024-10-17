// This file is licensed to you under the MIT License.

using Microsoft.Extensions.Options;
using OAuth;

public class UriAndAuthenticatorOptionsResolver<T>(IOptionsMonitor<T> options) : IOptionsResolver<T>
{
    async Task<T> IOptionsResolver<T>.ResolveAsync(HttpRequestMessage request, CancellationToken _) =>
        options.Get(CalculateKey(request));


    string CalculateKey(HttpRequestMessage request) =>
        request.Options.TryGetValue(new HttpRequestOptionsKey<string>("Authenticator"), out var authenticator) ?
            $"{authenticator}-{request.RequestUri}" :
            request.RequestUri.ToString();
}

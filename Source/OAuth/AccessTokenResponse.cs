// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Text.Json.Serialization;

namespace ReactiveAuthentication.OAuth;

public record AccessTokenResponse(
    [property: JsonPropertyName(OpenIdConnectParameterNames.AccessToken)] string AccessToken,
    [property: JsonPropertyName(OpenIdConnectParameterNames.TokenType)] string TokenType,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ExpiresIn)] int? ExpiresInSeconds,
    [property: JsonPropertyName(OpenIdConnectParameterNames.RefreshToken)] string? RefreshToken,
    [property: JsonPropertyName(OpenIdConnectParameterNames.Scope)] string? Scope,
    string Error,
    string ErrorDescription,
    Uri ErrorUri
    ) : ErrorResponse(Error, ErrorDescription, ErrorUri)
{
    public TimeSpan? ExpiresIn => ExpiresInSeconds is int expiry ? TimeSpan.FromSeconds(expiry) : null;
}

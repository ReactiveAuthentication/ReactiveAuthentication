// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OAuth;
using System;
using System.Text.Json.Serialization;

namespace Oidc;

public record TokenResponse(
    string AccessToken,
    string TokenType,
    int? ExpiresInSeconds,
    string? RefreshToken,
    string? Scope,
    string Error,
    string ErrorDescription,
    Uri ErrorUri,
    [property: JsonPropertyName(OpenIdConnectParameterNames.IdToken)] string IdToken
    ) : AccessTokenResponse(AccessToken, TokenType, ExpiresInSeconds, RefreshToken, Scope, Error, ErrorDescription, ErrorUri);

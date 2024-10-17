// This file is licensed to you under the MIT License.

using System;
using System.Text.Json.Serialization;

namespace Oidc;

public record ClientRegistrationResponse(
    [property: JsonPropertyName("client_id")] string ClientId,
    [property: JsonPropertyName("client_secret")] string? ClientSecret,
    [property: JsonPropertyName("registration_access_token")] string? RegistrationAccessToken,
    [property: JsonPropertyName("registration_client_uri")] Uri? RegistrationClientUri,
    [property: JsonPropertyName("client_id_issued_at")] DateTimeOffset? ClientIdIssuedAt,
    [property: JsonPropertyName("client_secret_expires_at")] int ClientSecretExpiresAt
    );

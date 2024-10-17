// Licensed under the MIT License. See LICENSE in the project root for license information.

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

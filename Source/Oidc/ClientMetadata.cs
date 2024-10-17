// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Oidc;

public record ClientMetadata(
    [property: JsonPropertyName("redirect_uris")] IEnumerable<Uri> RedirectUris,
    [property: JsonPropertyName("response_types")] IEnumerable<string>? ResponseTypes = null,
    [property: JsonPropertyName("grant_types")] IEnumerable<string>? GrantTypes = null,
    [property: JsonPropertyName("application_type")] string? ApplicationType = null,
    [property: JsonPropertyName("contacts")] IEnumerable<string>? Contacts = null,
    [property: JsonPropertyName("client_name")] string? ClientName = null,
    [property: JsonPropertyName("logo_uri")] Uri? LogoUri = null,
    [property: JsonPropertyName("client_uri")] Uri? ClientUri = null,
    [property: JsonPropertyName("policy_uri")] Uri? PolicyUri = null,
    [property: JsonPropertyName("tos_uri")] Uri? TosUri = null,
    [property: JsonPropertyName("jwks_uri")] Uri? JwksUri = null,
    [property: JsonPropertyName("jwks")] string? Jwks = null,
    [property: JsonPropertyName("sector_identifier_uri")] Uri? SectorIdentifierUri = null,
    [property: JsonPropertyName("subject_type")] string? SubjectType = null,
    [property: JsonPropertyName("id_token_signed_response_alg")] string? IdTokenSignedResponseAlg = null,
    [property: JsonPropertyName("id_token_encrypted_response_alg")] string? IdTokenEncryptedResponseAlg = null,
    [property: JsonPropertyName("id_token_encrypted_response_enc")] string? IdTokenEncryptedResponseEnc = null,
    [property: JsonPropertyName("request_object_signing_alg")] string? RequestObjectSigningAlg = null,
    [property: JsonPropertyName("request_object_encryption_alg")] string? RequestObjectEncryptionAlg = null,
    [property: JsonPropertyName("request_object_encryption_enc")] string? RequestObjectEncryptionEnc = null,
    [property: JsonPropertyName("token_endpoint_auth_method")] string? TokenEndpointAuthMethod = null,
    [property: JsonPropertyName("token_endpoint_auth_signing_alg")] string? TokenEndpointAuthSigningAlg = null,
    [property: JsonPropertyName("default_max_age")] int? DefaultMaxAgeSeconds = null,
    [property: JsonPropertyName("require_auth_time")] bool? RequireAuthTime = null,
    [property: JsonPropertyName("default_acr_values")] IEnumerable<string>? DefaultAcrValues = null,
    [property: JsonPropertyName("initiate_login_uri")] Uri? InitiateLoginUri = null,
    [property: JsonPropertyName("request_uris")] IEnumerable<Uri>? RequestUris = null
    );

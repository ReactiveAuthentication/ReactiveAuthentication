// This file is licensed to you under the MIT License.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Text.Json.Serialization;

namespace OAuth;

// https://www.rfc-editor.org/rfc/rfc6749#section-5.2
public record ErrorResponse(
    [property: JsonPropertyName(OpenIdConnectParameterNames.Error)] string Error,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ErrorDescription)] string ErrorDescription,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ErrorUri)] Uri ErrorUri);

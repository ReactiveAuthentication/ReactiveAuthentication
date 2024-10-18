// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Text.Json.Serialization;

namespace ReactiveAuthentication.OAuth;

// https://www.rfc-editor.org/rfc/rfc6749#section-5.2
public record ErrorResponse(
    [property: JsonPropertyName(OpenIdConnectParameterNames.Error)] string Error,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ErrorDescription)] string ErrorDescription,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ErrorUri)] Uri ErrorUri);

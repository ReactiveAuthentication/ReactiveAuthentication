// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Text.Json.Serialization;

namespace ReactiveAuthentication.OAuth;

// https://www.rfc-editor.org/rfc/rfc8628#section-3.2
public record DeviceAuthorizationResponse(
    // https://developers.facebook.com/docs/facebook-login/for-devices#:~:text=%7B%0A%20%20%22-,code,-%22%3A%20%2292a2b2e351f2b0b3503b2de251132f47
    [property: JsonPropertyName(OpenIdConnectParameterNames.Code)] string Code,
    [property: JsonPropertyName("device_code")] string DeviceCode,
    [property: JsonPropertyName("user_code")] string UserCode,
    [property: JsonPropertyName("verification_uri")] string VerificationUri,
    // https://developers.google.com/identity/protocols/oauth2/limited-input-device#:~:text=to%20your%20application.-,verification_url,-A%20URL%20that
    [property: JsonPropertyName("verification_url")] string VerificationUrl,
    [property: JsonPropertyName("verification_uri_complete")] string VerificationUriComplete,
    [property: JsonPropertyName(OpenIdConnectParameterNames.ExpiresIn)] int ExpiresIn,
    [property: JsonPropertyName("interval")] int Interval,
    string Error,
    string ErrorDescription,
    Uri ErrorUri
    ) : ErrorResponse(Error, ErrorDescription, ErrorUri)
{
    // TODO: Converter instead?
    public string VerificationAddress => VerificationUri ?? VerificationUrl;
    // TODO: Converter instead?
    public string DeviceVerificationCode => DeviceCode ?? Code;
}

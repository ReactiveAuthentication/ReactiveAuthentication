// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace DPoP;

public static class Authentication
{
    public static string GenerateProof(ISigningAlgorithmProvider algProvider, HttpMethod method, string uri) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor()
        {
            Claims = new Dictionary<string, object>()
            {
                [Vocabulary.Htm] = method.Method,
                [Vocabulary.Htu] = uri,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            },
            TokenType = Vocabulary.JoseHeader,
            Expires = DateTime.UtcNow.AddMinutes(3),
            IssuedAt = DateTime.UtcNow,
            AdditionalHeaderClaims = new Dictionary<string, object>()
            {
                [JwtHeaderParameterNames.Jwk] = algProvider.JWKClaims
            },
            SigningCredentials = new SigningCredentials(algProvider.SecurityKey, algProvider.AlgorithmName)
        });
}

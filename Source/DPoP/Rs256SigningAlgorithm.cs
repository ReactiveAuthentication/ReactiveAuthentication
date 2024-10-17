// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace DPoP;

public class Rs256SigningAlgorithm : ISigningAlgorithmProvider
{
    private readonly RSA alg;
    private readonly JsonWebKey jwk;

    public Rs256SigningAlgorithm()
    {
        alg = RSA.Create();
        jwk = JsonWebKeyConverter.ConvertFromSecurityKey(new RsaSecurityKey(alg.ExportParameters(false)));
    }

    bool IMatchable<string>.Matches(string target) => AlgorithmName == target;

    public string AlgorithmName => SecurityAlgorithms.RsaSha256;

    public Dictionary<string, object> JWKClaims => new()
    {
        [JsonWebKeyParameterNames.Kty] = jwk.Kty,
        [JsonWebKeyParameterNames.E] = jwk.E,
        [JsonWebKeyParameterNames.N] = jwk.N
    };

    public AsymmetricSecurityKey SecurityKey => new RsaSecurityKey(alg);
}

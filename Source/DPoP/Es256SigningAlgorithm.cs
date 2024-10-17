// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace DPoP;

public class Es256SigningAlgorithm : ISigningAlgorithmProvider
{
    private readonly ECDsa alg;
    private readonly JsonWebKey jwk;

    public Es256SigningAlgorithm()
    {
        alg = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var publicKey = ECDsa.Create(alg.ExportParameters(false));
        jwk = JsonWebKeyConverter.ConvertFromSecurityKey(new ECDsaSecurityKey(publicKey));
    }

    bool IMatchable<string>.Matches(string target) => AlgorithmName == target;

    public string AlgorithmName => SecurityAlgorithms.EcdsaSha256;

    public Dictionary<string, object> JWKClaims => new()
    {
        [JsonWebKeyParameterNames.Kty] = jwk.Kty,
        [JsonWebKeyParameterNames.X] = jwk.X,
        [JsonWebKeyParameterNames.Y] = jwk.Y,
        [JsonWebKeyParameterNames.Crv] = jwk.Crv
    };

    public AsymmetricSecurityKey SecurityKey => new ECDsaSecurityKey(alg);
}

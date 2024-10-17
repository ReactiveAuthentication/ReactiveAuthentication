// Licensed under the MIT License. See LICENSE in the project root for license information.

using Api;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;

namespace DPoP;

public interface ISigningAlgorithmProvider : IMatchable<string>
{
    string AlgorithmName { get; }
    Dictionary<string, object> JWKClaims { get; }
    AsymmetricSecurityKey SecurityKey { get; }
}

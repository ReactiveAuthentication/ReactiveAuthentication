// This file is licensed to you under the MIT License.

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

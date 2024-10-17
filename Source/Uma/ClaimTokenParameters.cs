// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Collections.Generic;
using System.Net.Http;

namespace Uma;

public class ClaimTokenParameters(string? ClaimToken, string? ClaimTokenFormat, string? Pct = null, string? Rpt = null, string? Scope = null)
{
    public FormUrlEncodedContent ToContent(string ticket)
    {
        var payload = new List<KeyValuePair<string, string>>(
        [
            new KeyValuePair<string, string>(OpenIdConnectParameterNames.GrantType, Vocabulary.UmaTicketGrantType),
            new KeyValuePair<string, string>(Vocabulary.Ticket, ticket)
        ]);

        if (ClaimToken is not null)
        {
            payload.Add(new KeyValuePair<string, string>(Vocabulary.ClaimToken, ClaimToken));
        }

        if (ClaimTokenFormat is not null)
        {
            payload.Add(new KeyValuePair<string, string>(Vocabulary.ClaimTokenFormat, ClaimTokenFormat));
        }

        if (Pct is not null)
        {
            payload.Add(new KeyValuePair<string, string>(Vocabulary.Pct, Pct));
        }

        if (Rpt is not null)
        {
            payload.Add(new KeyValuePair<string, string>(Vocabulary.Rpt, Rpt));
        }

        if (Scope is not null)
        {
            payload.Add(new KeyValuePair<string, string>(Vocabulary.Scope, Scope));
        }

        return new FormUrlEncodedContent(payload);
    }
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Logging;
using System;
using static Microsoft.Extensions.Logging.LogLevel;

namespace ReactiveAuthentication.Handler;

internal static partial class LoggerExtensions
{
    [LoggerMessage(Message = "Reactive authentication started", Level = Information)]
    internal static partial void Initiate(this ILogger logger);

    [LoggerMessage(Message = "ResolverDoesNotMatch", Level = Information)]
    internal static partial void ResolverDoesNotMatch(this ILogger logger);

    [LoggerMessage(Message = "PreemptiveChallengeIsNull", Level = Information)]
    internal static partial void PreemptiveChallengeIsNull(this ILogger logger);

    [LoggerMessage(Message = "ReactiveChallengeIsNull", Level = Information)]
    internal static partial void ReactiveChallengeIsNull(this ILogger logger);

    [LoggerMessage(Message = "Authenticator {Authenticator} does not match request {Request}", Level = Information)]
    internal static partial void AuthenticatorDoesNotMatch(this ILogger logger, string authenticator, string request);

    [LoggerMessage(Message = "Using cached authenticator {Authenticator} for request {Request}", Level = Information)]
    internal static partial void CacheHit(this ILogger logger, string authenticator, string request);

    [LoggerMessage(Message = "Request upgraded from cache was not OK", Level = Information)]
    internal static partial void CachedWasNotOk(this ILogger logger);

    [LoggerMessage(Message = "Request upgraded from cache was OK", Level = Information)]
    internal static partial void CachedWasOk(this ILogger logger);

    [LoggerMessage(Message = "Using Authenticator {Authenticator} for request {Request}", Level = Information)]
    internal static partial void UseAuthenticator(this ILogger logger, string authenticator, string request);

    [LoggerMessage(Message = "UpgradedResponseIsNotOk", Level = Information)]
    internal static partial void UpgradedResponseIsNotOk(this ILogger logger);

    [LoggerMessage(Message = "SendingOriginalRequest", Level = Information)]
    internal static partial void SendingOriginalRequest(this ILogger logger);

    [LoggerMessage(Message = "EndOfAlgo", Level = Information)]
    internal static partial void EndOfAlgo(this ILogger logger);

    [LoggerMessage(Message = "Error during challenge resolution", Level = Warning)]
    internal static partial void ErrorDuringChallengeResolution(this ILogger logger, Exception e);

    [LoggerMessage(Message = "Error during authentication", Level = Warning)]
    internal static partial void ErrorDuringAuthentication(this ILogger logger, Exception e);
}

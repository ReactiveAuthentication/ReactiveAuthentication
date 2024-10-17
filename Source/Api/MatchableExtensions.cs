// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Api;

public static class MatchableExtensions
{
    public static bool Match<TItem, TTarget>(this IEnumerable<TItem> matchables, IEnumerable<TTarget> targets, [NotNullWhen(true)] out TItem? first) where TItem : IMatchable<TTarget>
    {
        first = matchables.FirstOrDefault(item => targets.Any(target => item.Matches(target)));
        return first is not null;
    }

    public static IEnumerable<TItem> Matching<TItem, TTarget>(this IEnumerable<TItem> mathcables, TTarget target) where TItem : IMatchable<TTarget> =>
        from matchable in mathcables
        where matchable.Matches(target)
        select matchable;
}

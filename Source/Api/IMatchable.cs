// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Api;

public interface IMatchable<T>
{
    bool Matches(T target);
}

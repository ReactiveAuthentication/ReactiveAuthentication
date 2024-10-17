// This file is licensed to you under the MIT License.

namespace Api;

public interface IMatchable<T>
{
    bool Matches(T target);
}

namespace Api;

public interface IMatchable<T>
{
    bool Matches(T target);
}

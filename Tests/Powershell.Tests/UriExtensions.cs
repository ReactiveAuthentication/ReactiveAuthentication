namespace System.Net.Http;

public static class UriExtensions
{
    public static bool IsContainer(this Uri uri) => uri.ToString().EndsWith('/');
}

// This file is licensed to you under the MIT License.

namespace System.Net.Http;

public static class UriExtensions
{
    public static bool IsContainer(this Uri uri) => uri.ToString().EndsWith('/');
}

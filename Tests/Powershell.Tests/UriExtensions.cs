// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace System.Net.Http;

public static class UriExtensions
{
    public static bool IsContainer(this Uri uri) => uri.ToString().EndsWith('/');
}

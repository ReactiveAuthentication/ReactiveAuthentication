// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace ReactiveAuthentication.OAuth;

public class AuthorizationCodeOptions
{
    public Func<Uri, Task<string>> RedirectToAuthorizationCallback { get; set; } = NotImplemented;
    public string ClientId { get; set; }
    public string RedirectUri { get; set; }
    public string ClientSecret { get; set; }
    public TimeSpan RedirectBackTimeout { get; set; } = TimeSpan.FromMinutes(1);

    private static Task<string> NotImplemented(Uri _) => throw new NotImplementedException();

    async public Task<string> ConsolePrompter(Uri authorizationUri)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add(RedirectUri);
        listener.Start();

        using var browser = Process.Start(new ProcessStartInfo
        {
            FileName = authorizationUri.ToString(),
            UseShellExecute = true
        });

        var context = await listener.GetContextAsync().WaitAsync(RedirectBackTimeout, TimeProvider.System);
        using var writer = new StreamWriter(context.Response.OutputStream);
        writer.Write($@"
<html>
    <body>
        <dl>
            <dt>code</dt>
            <dd>{context.Request.QueryString["code"]}</dd>
        </dl>
    </body>
</html>
");
        await Task.Delay(500);

        return context.Request.QueryString["code"] ?? throw new Exception();
    }

    public static void ConfigureWithConsole(AuthorizationCodeOptions options) => options.RedirectToAuthorizationCallback = options.ConsolePrompter;
}

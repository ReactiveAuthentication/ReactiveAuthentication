// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Diagnostics;

namespace ReactiveAuthentication.OAuth;

public class DeviceCodeOptions
{
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public TimeSpan TokenPollingTimeout { get; set; } = TimeSpan.FromMinutes(1);
    public Action<string, string> RedirectToAuthorizationCallback { get; set; } = NotImplemented;

    private static void NotImplemented(string _, string __) => throw new NotImplementedException();

    public void ConsolePrompter(string verificationEndpoint, string userCode)
    {
        Console.WriteLine();
        Console.WriteLine($"Use code [{userCode}] in launched browser");
        Console.WriteLine();

        Process.Start(new ProcessStartInfo
        {
            FileName = verificationEndpoint,
            UseShellExecute = true
        });
    }

    public static void ConfigureWithConsole(DeviceCodeOptions options) => options.RedirectToAuthorizationCallback = options.ConsolePrompter;
}

// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Configuration;
using System.Management.Automation;
using System.Security;

namespace Powershell.Tests;

[TestClass]
public class PowershellTest
{
    private readonly string clientId;
    private readonly string clientSecret;
    private readonly string storageUri;
    private readonly string oidcUri;

    public PowershellTest()
    {
        var envs = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile($"appsettings.Test.json", true)
            .AddEnvironmentVariables()
            .Build();

        clientId = envs.GetRequiredSection("TEST_OIDC_CLIENT_ID").Value;
        clientSecret = envs.GetRequiredSection("TEST_OIDC_CLIENT_SECRET").Value;
        oidcUri = envs.GetRequiredSection("TEST_OIDC_SERVER_URI").Value;
        storageUri = envs.GetRequiredSection("TEST_STORAGE_URI").Value;
    }

    [TestMethod]
    public void Start()
    {
        var ps = PowerShell.Create();

        ps.AddStatement().AddCommand("Import-Module")
            .AddParameter("Name", ".\\\\Powershell.Tests.dll")
            .AddParameter("Verbose");

        var secureString = new SecureString();
        foreach (var ch in clientSecret)
        {
            secureString.AppendChar(ch);
        }

        var creds = new PSCredential(clientId, secureString);

        ps.AddStatement()
            .AddCommand("New-PSDrive")
            .AddParameter("PSProvider", SolidProvider.ProviderName)
            .AddParameter("Name", SolidProvider.ProviderName)
            .AddParameter("Credential", creds)
            .AddParameter("Root", storageUri)
            .AddParameter("OidcUri", oidcUri)
            .AddParameter("Verbose");

        ps.AddStatement()
            .AddCommand("cd")
            .AddParameter("Path", $"{SolidProvider.ProviderName}:")
            .AddParameter("Verbose");

        ps.AddStatement()
            .AddCommand("ls")
            .AddParameter("Verbose");

        var ls = ps.Invoke();

        ls.Should().NotBeEmpty();
        ps.HadErrors.Should().BeFalse();
    }
}

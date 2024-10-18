// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReactiveAuthentication.OAuth;
using System.Management.Automation;
using System.Management.Automation.Provider;
using System.Runtime.InteropServices;
using VDS.RDF;

namespace Powershell.Tests;

[CmdletProvider(ProviderName, ProviderCapabilities.Credentials)]
public partial class SolidProvider : NavigationCmdletProvider, IContentCmdletProvider
{
    public const string ProviderName = "Solid";

    private static string Resolve(string baseUri, string uri) => new Uri(new Uri(baseUri), uri).AbsoluteUri;

    protected override ProviderInfo Start(ProviderInfo providerInfo)
    {
        WriteVerbose("Start");
        return providerInfo;
    }

    protected override PSDriveInfo NewDrive(PSDriveInfo drive)
    {
        WriteVerbose("NewDrive");
        var uri = (DynamicParameters as NewDriveAdditionalParameters).OidcUri;

        return new SolidDriveInfo(drive, Credential, uri);
    }

    protected override object NewDriveDynamicParameters()
    {
        WriteVerbose("NewDriveDynamicParameters");
        return new NewDriveAdditionalParameters();
    }

    public class NewDriveAdditionalParameters
    {
        [Parameter(Mandatory = true)]
        public Uri OidcUri { get; set; }
    }

    protected override PSDriveInfo RemoveDrive(PSDriveInfo drive)
    {
        WriteVerbose("RemoveDrive");
        return drive;
    }

    protected override string[] ExpandPath(string path)
    {
        WriteVerbose($"ExpandPath {path}");
        return base.ExpandPath(path);
    }

    protected override string MakePath(string parent, string child)
    {
        WriteVerbose($"MakePath {parent} - {child}");
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;
        if (string.IsNullOrEmpty(child))
        {
            return parent;
        }

        if (string.IsNullOrEmpty(parent))
        {
            return Resolve(solidDriveInfo.Root, child);
        }

        var result = Resolve(Resolve(solidDriveInfo.Root, parent), child);
        WriteVerbose($"Makepath result {result}");
        return result;
    }

    protected override bool ConvertPath(string path, string filter, ref string updatedPath, ref string updatedFilter)
    {
        WriteVerbose($"ConvertPath {path} - {filter}");
        return base.ConvertPath(path, filter, ref updatedPath, ref updatedFilter);
    }

    protected override string NormalizeRelativePath(string path, string basePath)
    {
        WriteVerbose($"NormalizeRelativePath {path} - {basePath}");
        return base.NormalizeRelativePath(path, basePath);
    }

    protected override bool IsValidPath(string path)
    {
        WriteVerbose($"IsValidPath {path}");
        return Uri.IsWellFormedUriString(path, UriKind.RelativeOrAbsolute);
    }

    protected override void GetItem(string path)
    {
        WriteVerbose($"GetItem {path}");
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;

        var result = solidDriveInfo.Client.GetAsync(new Uri(path)).Result;

        WriteItemObject(result.StatusCode, path, false);
    }

    protected override void GetChildItems(string path, bool recurse)
    {
        WriteVerbose($"GetChildItems {path}");
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;
        var uri = string.IsNullOrEmpty(path) ? new Uri(solidDriveInfo.Root) : new Uri(path);
        var result = solidDriveInfo.Client.GetAsync(uri).Result.AsGraphAsync().Result;
        foreach (var resource in result.AsSolidContainer().AllResources)
        {
            WriteItemObject(resource.AbsoluteUri, path, resource.IsContainer());
        }
    }

    protected override string GetParentPath(string path, string root)
    {
        WriteVerbose($"GetParentPath {path}");
        return Resolve(Resolve(root, path), "..");
    }

    protected override string GetChildName(string path)
    {
        WriteVerbose($"GetChildName {path}");
        return path;
    }

    protected override bool ItemExists(string path)
    {
        WriteVerbose($"ItemExists  {path}");
        return true;
    }

    protected override bool IsItemContainer(string path)
    {
        WriteVerbose($"IsItemContainer {path}");
        return new Uri(path).IsContainer();
    }

    protected override void NewItem(string path, string itemTypeName, object newItemValue)
    {
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;
        if (itemTypeName is not null && itemTypeName.Equals("Directory"))
        {
            path += "/";
        }

        var result = solidDriveInfo.Client.PutAsync(path, new StreamContent(Stream.Null)).Result;
        WriteVerbose($"NewItem {result.StatusCode}");
    }

    public void ClearContent(string path) => WriteVerbose($"ClearContent {path}");

    public object ClearContentDynamicParameters(string path)
    {
        WriteVerbose($"ClearContentDynamicParameters {path}");
        return null;
    }

    public IContentReader GetContentReader(string path)
    {
        WriteVerbose($"GetContentReader {path}");
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;
        var content = solidDriveInfo.Client.GetAsync(new Uri(path)).Result;

        return new ContentReader(content);
    }

    public object GetContentReaderDynamicParameters(string path)
    {
        WriteVerbose($"GetContentReaderDynamicParameters {path}");
        return null;
    }

    public IContentWriter GetContentWriter(string path)
    {
        WriteVerbose($"GetContentWriter {path}");
        var solidDriveInfo = PSDriveInfo as SolidDriveInfo;

        return new ContentWriter(solidDriveInfo.Client, new Uri(path));
    }

    public object GetContentWriterDynamicParameters(string path)
    {
        WriteVerbose($"GetContentWriterDynamicParameters {path}");
        return null;
    }

    public class OidcCredentialsResolver(PSCredential credential) : ICredentialsResolver
    {
        public async Task<Credentials> ResolveAsync(HttpRequestMessage _, CancellationToken cancellationToken = default)
        {
            var ptr = Marshal.SecureStringToCoTaskMemUnicode(credential.Password);
            var clientSecret = Marshal.PtrToStringUni(ptr);
            Marshal.ZeroFreeCoTaskMemUnicode(ptr);

            return await Task.FromResult(new Credentials(credential.UserName, clientSecret));
        }
    }
}

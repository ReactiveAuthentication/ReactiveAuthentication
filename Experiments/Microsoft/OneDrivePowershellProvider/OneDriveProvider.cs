// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.ODataErrors;
using System.Management.Automation;
using System.Management.Automation.Provider;
using System.Security;

namespace OneDrivePowershellProvider;

[CmdletProvider(ProviderName, ProviderCapabilities.Credentials)]
[OutputType(typeof(ItemInfo), ProviderCmdlet = ProviderCmdlet.GetChildItem)]
[OutputType(typeof(ItemInfo), ProviderCmdlet = ProviderCmdlet.GetItem)]
public class OneDriveProvider : NavigationCmdletProvider, IContentCmdletProvider
{
    public const string ProviderName = "OneDrive";

    protected override PSDriveInfo NewDrive(PSDriveInfo drive)
    {
        var config = new ConfigurationBuilder().AddUserSecrets<OneDriveProvider>().AddEnvironmentVariables().Build();
        var newDriveArgs = DynamicParameters as NewDriveAdditionalParameters;
        var credential = newDriveArgs?.UseEnvironmentVariables == true ? newDriveArgs.CredentialFromEnvironmentVariable(config) : Credential;
        var oidcUri = newDriveArgs?.UseEnvironmentVariables == true ? newDriveArgs.OidcUriFromEnvironmentVariable(config) : newDriveArgs.OidcUri;
        var redirectUri = newDriveArgs?.UseEnvironmentVariables == true ? newDriveArgs.RedirectUriFromEnvironmentVariable(config) : newDriveArgs.RedirectUri;
        return new OneDriveDriveInfo(drive, oidcUri, credential.UserName, credential.Password, redirectUri);
    }

    protected override object NewDriveDynamicParameters()
    {
        return new NewDriveAdditionalParameters();
    }

    public class NewDriveAdditionalParameters
    {
        private PSCredential credential;
        private string? oidcUri;

        public PSCredential? CredentialFromEnvironmentVariable(IConfigurationRoot config)
        {
            if (config.GetSection("ClientId") is null ||
                    config.GetSection("ClientSecret") is null)
                return null;
            var clientId = config.GetSection("ClientId").Value;
            var plainClientSecret = config.GetSection("ClientSecret").Value;
            var secureString = new SecureString();
            foreach (var item in plainClientSecret.ToCharArray())
            {
                secureString.AppendChar(item);
            }

            return new PSCredential(clientId, secureString);
        }

        public string? OidcUriFromEnvironmentVariable(IConfigurationRoot config)
        {
            return config.GetSection("Uri").Value;
        }

        public Uri? RedirectUriFromEnvironmentVariable(IConfigurationRoot config)
        {
            return new Uri(config.GetSection("RedirectUri").Value);
        }

        [Parameter]
        public string OidcUri { get; set; }

        [Parameter]
        public Uri RedirectUri { get; set; }

        [Parameter]
        public SwitchParameter UseEnvironmentVariables { get; set; }

    }

    protected override void GetChildItems(string path, bool recurse)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        var children = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).Children.GetAsync().Result;

        children.Value.ForEach(child => WriteItemObject(new ItemInfo(child), child.Name, child.Folder is not null));
    }

    public class ItemInfo(DriveItem driveItem)
    {
        public string Name => driveItem.Name;
        public FileAttributes Mode => driveItem.Folder is null ? FileAttributes.Normal : FileAttributes.Directory;
        public DateTimeOffset? LastWriteTime => driveItem.LastModifiedDateTime;
        public long? Length => driveItem.Size;
    }

    protected override void GetItem(string path)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        var item = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).GetAsync().Result;

        WriteItemObject(new ItemInfo(item), item.WebUrl, item.Folder is not null);
    }

    protected override bool ItemExists(string path)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        try
        {
            var item = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).GetAsync().Result;
        }
        catch (AggregateException ex) when (ex.InnerException is ODataError e && e.ResponseStatusCode == 404)
        {
            return false;
        }

        return true;
    }

    protected override bool IsItemContainer(string path)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        var item = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).GetAsync().Result;

        return item.Folder is not null;
    }

    protected override void NewItem(string path, string itemTypeName, object newItemValue)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        var driveItem = new DriveItem()
        {
            Name = Path.GetFileName(path),
            Folder = itemTypeName.Equals("Directory") ? new Folder() : null
        };

        var _ = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).PatchAsync(driveItem).Result;
    }

    protected override string MakePath(string parent, string child)
    {
        if (string.IsNullOrEmpty(child))
        {
            return parent;
        }

        if (string.IsNullOrEmpty(parent) || parent == "\\")
        {
            return child;
        }

        return base.MakePath(parent, child);
    }

    public IContentReader? GetContentReader(string path)
    {
        var info = PSDriveInfo as OneDriveDriveInfo;

        var stream = info!.Client.Drives[info.DriveId].Root.ItemWithPath(path).Content.GetAsync().Result;

        return new ContentReader(stream);
    }

    public object? GetContentReaderDynamicParameters(string path)
    {
        return null;
    }


    public void ClearContent(string path)
    {
        throw new NotImplementedException();
    }

    public object? ClearContentDynamicParameters(string path)
    {
        throw new NotImplementedException();
    }

    public IContentWriter? GetContentWriter(string path)
    {
        throw new NotImplementedException();
    }

    public object? GetContentWriterDynamicParameters(string path)
    {
        throw new NotImplementedException();
    }

    protected override bool IsValidPath(string path)
    {
        WriteInformation($"IsValidPath: {path}", []);
        return true;
    }
}

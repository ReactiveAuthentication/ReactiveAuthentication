// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections;
using System.Management.Automation.Provider;

namespace Powershell.Tests;

internal class ContentWriter(HttpClient solidClient, Uri path) : IContentWriter
{
    public IList Write(IList content)
    {
        using (var stream = new MemoryStream())
        {
            using (var writer = new StreamWriter(stream))
            {
                foreach (var line in content)
                {
                    writer.WriteLine(line);
                }
            }

            var response = solidClient.PutAsync(path.ToString(), new StreamContent(stream)).Result;
        }

        return content;
    }

    public void Close()
    {

    }

    public void Dispose()
    {
    }

    public void Seek(long offset, SeekOrigin origin) => throw new NotImplementedException();

}

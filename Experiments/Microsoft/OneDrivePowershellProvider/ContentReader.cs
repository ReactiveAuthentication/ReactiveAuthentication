// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections;
using System.Management.Automation.Provider;

namespace OneDrivePowershellProvider;

internal class ContentReader(Stream stream) : IContentReader
{
    private readonly StreamReader reader = new(stream);

    IList IContentReader.Read(long readCount)
    {
        if (reader.Peek() == -1)
        {
            return null;
        }
        var list = new List<string>();
        for (var i = 0; i < readCount; i++)
        {
            list.Add(reader.ReadLine());
        }
        
        return list;
    }

    void IContentReader.Close() => reader.Close();

    void IDisposable.Dispose() => reader.Dispose();

    void IContentReader.Seek(long offset, SeekOrigin origin) => throw new NotImplementedException();
}

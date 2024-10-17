// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections;
using System.Management.Automation.Provider;
using VDS.RDF;

namespace Powershell.Tests;

internal class ContentReader(HttpResponseMessage response) : IContentReader
{
    private readonly StreamReader reader = new(response.Content.ReadAsStreamAsync().Result);
    private readonly IEnumerator<Triple> enumerator = response.AsGraphAsync().Result.Triples.GetEnumerator();

    IList IContentReader.Read(long readCount)
    {
        List<Triple> result = [];
        for (var i = 0; i < readCount; i++)
        {
            if (enumerator.MoveNext())
            {
                result.Add(enumerator.Current);
            }
        }

        return result.Count > 0 ? result : null;
        //return reader.ReadLine() is string line ? new string[] { line } : null;
    }

    void IContentReader.Close() => reader.Close();

    void IDisposable.Dispose() => reader.Dispose();

    void IContentReader.Seek(long offset, SeekOrigin origin) => throw new NotImplementedException();
}

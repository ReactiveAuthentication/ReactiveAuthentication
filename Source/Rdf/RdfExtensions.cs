// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Threading.Tasks;
using VDS.RDF;

namespace System.Net.Http;

public static class RdfExtensions
{
    public static async Task<IGraph> AsGraphAsync(this HttpResponseMessage response)
    {
        var parser = MimeTypesHelper.GetParser(response.Content.Headers.ContentType.MediaType);
        var graph = new Graph
        {
            BaseUri = response.RequestMessage.RequestUri
        };
        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync().ConfigureAwait(false));
        parser.Load(graph, reader);

        return graph;
    }
}

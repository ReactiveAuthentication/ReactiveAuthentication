// Licensed under the MIT License. See LICENSE in the project root for license information.

using Rdf;

namespace VDS.RDF;

public static class SolidExtensions
{
    public static SolidContainer AsSolidContainer(this IGraph graph) => new(graph);
}

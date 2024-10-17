// This file is licensed to you under the MIT License.

using Rdf;

namespace VDS.RDF;

public static class SolidExtensions
{
    public static SolidContainer AsSolidContainer(this IGraph graph) => new(graph);
}

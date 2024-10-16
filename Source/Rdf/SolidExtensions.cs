using Rdf;

namespace VDS.RDF;

public static class SolidExtensions
{
    public static SolidContainer AsSolidContainer(this IGraph graph) => new(graph);
}

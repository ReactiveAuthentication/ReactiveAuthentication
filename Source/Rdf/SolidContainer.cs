// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Collections.Generic;
using System.Linq;
using VDS.RDF;

namespace Rdf;

public class SolidContainer(IGraph graph) : WrapperGraph(graph)
{
    private INode Contains => CreateUriNode(new Uri("http://www.w3.org/ns/ldp#contains"));

    public IUriNode Resource => GetUriNode(BaseUri);

    public IEnumerable<Uri> AllResources =>
        from triple in GetTriplesWithSubjectPredicate(Resource, Contains)
        let o = triple.Object as IUriNode
        select o.Uri;
}

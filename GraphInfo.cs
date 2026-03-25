using MyLibrary;
using System;

namespace MyLibrary
{
    public sealed class GraphInfo
    {
        public int VertexCount { get; set; }
        public int EdgeCount { get; set; }
        public bool Directed { get; set; }
        public bool Connected { get; set; }
        public int[] Degrees { get; set; }

        public bool Eulerian { get; set; }
        public bool SemiEulerian { get; set; }
        public bool? AcyclicDirected { get; set; }

        public int? Radius { get; set; }
        public int? Diameter { get; set; }
    }

    public static class GraphAnalysis
    {
        public static GraphInfo GetInfo(Graph g)
        {
            int edges = g.Directed
                ? g.GetEdgeList(false, false).Count
                : g.GetEdgeList(false, true).Count;

            int[] deg = new int[g.VertexCount];
            for (int i = 0; i < g.VertexCount; i++) deg[i] = g.Degree(i);

            bool connected = GraphAlgorithms.IsConnected(g);

            bool eul = (!g.Directed) && GraphAlgorithms.IsEulerian(g);
            bool semi = (!g.Directed) && GraphAlgorithms.IsSemiEulerian(g);

            bool? acyclic = null;
            if (g.Directed)
            {
                try { acyclic = GraphAlgorithms.IsAcyclic(g); }
                catch { acyclic = null; }
            }

            int? radius = null, diameter = null;
            if (!g.Directed)
            {
                radius = GraphAlgorithms.Radius(g);
                diameter = GraphAlgorithms.Diameter(g);
            }

            return new GraphInfo
            {
                VertexCount = g.VertexCount,
                EdgeCount = edges,
                Directed = g.Directed,
                Connected = connected,
                Degrees = deg,
                Eulerian = eul,
                SemiEulerian = semi,
                AcyclicDirected = acyclic,
                Radius = radius,
                Diameter = diameter
            };
        }
    }
}
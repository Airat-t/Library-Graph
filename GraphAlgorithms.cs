
using MyLibrary;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyLibrary
{
    public static class GraphAlgorithms
    {
        // ---------------- BFS traversal ----------------
        public static List<int> BFSTraversal(Graph g, int start)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return new List<int>();

            ValidateVertex(g, start);

            bool[] visited = new bool[g.VertexCount];
            List<int> order = new List<int>();
            Queue<int> q = new Queue<int>();

            visited[start] = true;
            q.Enqueue(start);

            while (q.Count > 0)
            {
                int v = q.Dequeue();
                order.Add(v);

                foreach (int to in g.Neighbors(v).Keys)
                {
                    if (!visited[to])
                    {
                        visited[to] = true;
                        q.Enqueue(to);
                    }
                }
            }

            return order;
        }

        // ---------------- DFS traversal ----------------
        public static List<int> DFSTraversal(Graph g, int start)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return new List<int>();

            ValidateVertex(g, start);

            bool[] visited = new bool[g.VertexCount];
            List<int> order = new List<int>();
            Stack<int> st = new Stack<int>();
            st.Push(start);

            while (st.Count > 0)
            {
                int v = st.Pop();
                if (visited[v]) continue;

                visited[v] = true;
                order.Add(v);

                foreach (int to in g.Neighbors(v).Keys)
                    if (!visited[to]) st.Push(to);
            }

            return order;
        }

        // ---------------- Connected ----------------
        public static bool IsConnected(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return true;

            var order = BFSTraversal(g, 0);
            return order.Count == g.VertexCount;
        }

        // Компоненты связности (для ориентированного — по направлению, т.е. слабую связность не ищем)
        public static List<List<int>> ConnectedComponents(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));

            int n = g.VertexCount;
            bool[] visited = new bool[n];
            List<List<int>> comps = new List<List<int>>();

            for (int i = 0; i < n; i++)
            {
                if (visited[i]) continue;

                List<int> comp = new List<int>();
                Stack<int> st = new Stack<int>();
                st.Push(i);

                while (st.Count > 0)
                {
                    int v = st.Pop();
                    if (visited[v]) continue;

                    visited[v] = true;
                    comp.Add(v);

                    foreach (int to in g.Neighbors(v).Keys)
                        if (!visited[to]) st.Push(to);
                }

                comps.Add(comp);
            }

            return comps;
        }

        // ---------------- Find path (BFS + восстановление) ----------------
        public static List<int> FindPath(Graph g, int start, int end)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return null;

            ValidateVertex(g, start);
            ValidateVertex(g, end);

            int n = g.VertexCount;
            bool[] vis = new bool[n];
            int[] parent = new int[n];
            for (int i = 0; i < n; i++) parent[i] = -1;

            Queue<int> q = new Queue<int>();
            vis[start] = true;
            q.Enqueue(start);

            while (q.Count > 0)
            {
                int v = q.Dequeue();
                if (v == end) break;

                foreach (int to in g.Neighbors(v).Keys)
                {
                    if (vis[to]) continue;
                    vis[to] = true;
                    parent[to] = v;
                    q.Enqueue(to);
                }
            }

            if (!vis[end]) return null;

            List<int> path = new List<int>();
            for (int cur = end; cur != -1; cur = parent[cur])
                path.Add(cur);
            path.Reverse();

            return path;
        }

        // ---------------- Acyclic check (directed) ----------------
        public static bool IsAcyclic(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (!g.Directed) throw new ArgumentException("IsAcyclic применим только к ориентированным графам.");

            int n = g.VertexCount;
            int[] state = new int[n]; // 0=unvisited, 1=visiting, 2=done

            for (int i = 0; i < n; i++)
            {
                if (state[i] == 0)
                {
                    if (!DfsAcyclic(g, i, state))
                        return false;
                }
            }

            return true;
        }

        private static bool DfsAcyclic(Graph g, int v, int[] state)
        {
            state[v] = 1;

            foreach (int to in g.Neighbors(v).Keys)
            {
                if (state[to] == 1) return false; // back edge => cycle
                if (state[to] == 0)
                {
                    if (!DfsAcyclic(g, to, state)) return false;
                }
            }

            state[v] = 2;
            return true;
        }

        // ---------------- Euler checks ----------------
        public static bool IsEulerian(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.Directed) return false;

            if (!IsConnectedIgnoringIsolated(g)) return false;

            for (int v = 0; v < g.VertexCount; v++)
                if (g.Degree(v) % 2 != 0) return false;

            return true;
        }

        public static bool IsSemiEulerian(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.Directed) return false;

            if (!IsConnectedIgnoringIsolated(g)) return false;

            int odd = 0;
            for (int v = 0; v < g.VertexCount; v++)
                if (g.Degree(v) % 2 != 0) odd++;

            return odd == 0 || odd == 2;
        }

        // Эйлеров путь/цикл методом Флёри. Возвращает маршрут (список вершин) или null.
        public static List<int> FindEulerianTrailFleury(Graph g, int start)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.Directed) throw new ArgumentException("Fleury применим только к неориентированным графам.");
            if (g.VertexCount == 0) return new List<int>();

            if (!IsSemiEulerian(g)) return null;

            Graph work = g.Clone();

            // если 2 нечётные — стартуем с нечётной
            List<int> odd = new List<int>();
            for (int v = 0; v < work.VertexCount; v++)
                if (work.Degree(v) % 2 != 0) odd.Add(v);

            if (odd.Count == 2) start = odd[0];
            ValidateVertex(work, start);

            List<int> trail = new List<int>();
            int u = start;
            trail.Add(u);

            while (work.Degree(u) > 0)
            {
                int next = -1;
                var neighbors = work.Neighbors(u).Keys.ToList();

                foreach (int v in neighbors)
                {
                    if (IsValidNextEdgeFleury(work, u, v))
                    {
                        next = v;
                        break;
                    }
                }

                if (next == -1) break;

                work.RemoveEdge(u, next, 1);
                u = next;
                trail.Add(u);
            }

            return trail;
        }

        private static bool IsValidNextEdgeFleury(Graph g, int u, int v)
        {
            // если единственный выбор — берём
            if (g.Neighbors(u).Count == 1) return true;

            int c1 = ReachableCountUndirected(g, u);
            g.RemoveEdge(u, v, 1);
            int c2 = ReachableCountUndirected(g, u);
            g.AddEdge(u, v, 1.0, 0, 1);

            // если достижимость уменьшилась — было мостом, не берём (если есть альтернатива)
            return c2 == c1;
        }

        // Вспомогательная: связность без изолированных вершин
        private static bool IsConnectedIgnoringIsolated(Graph g)
        {
            int start = -1;
            for (int i = 0; i < g.VertexCount; i++)
            {
                if (g.Degree(i) > 0)
                {
                    start = i;
                    break;
                }
            }

            if (start == -1) return true; // нет рёбер вообще

            bool[] visited = new bool[g.VertexCount];
            Queue<int> q = new Queue<int>();
            visited[start] = true;
            q.Enqueue(start);

            while (q.Count > 0)
            {
                int v = q.Dequeue();
                foreach (int to in g.Neighbors(v).Keys)
                {
                    if (!visited[to])
                    {
                        visited[to] = true;
                        q.Enqueue(to);
                    }
                }
            }

            for (int i = 0; i < g.VertexCount; i++)
                if (g.Degree(i) > 0 && !visited[i])
                    return false;

            return true;
        }

        private static int ReachableCountUndirected(Graph g, int start)
        {
            bool[] vis = new bool[g.VertexCount];
            Stack<int> st = new Stack<int>();
            st.Push(start);
            int cnt = 0;

            while (st.Count > 0)
            {
                int v = st.Pop();
                if (vis[v]) continue;
                vis[v] = true;
                cnt++;

                foreach (int to in g.Neighbors(v).Keys)
                    if (!vis[to]) st.Push(to);
            }

            return cnt;
        }

        // ---------------- Hamiltonian (проверка наличия гамильтонова цикла) ----------------
        public static bool IsHamiltonian(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return false;

            int n = g.VertexCount;

            // Для ориентированного тоже можно проверять (по дугам)
            // Но если совсем несвязный — точно нет
            if (!IsConnected(g) && !g.Directed) return false;

            int[] path = new int[n];
            bool[] used = new bool[n];

            for (int start = 0; start < n; start++)
            {
                for (int i = 0; i < n; i++) used[i] = false;
                used[start] = true;
                path[0] = start;

                if (BacktrackHamilton(g, path, used, pos: 1, startVertex: start))
                    return true;
            }

            return false;
        }

        private static bool BacktrackHamilton(Graph g, int[] path, bool[] used, int pos, int startVertex)
        {
            int n = path.Length;

            if (pos == n)
            {
                // цикл: последняя -> первая
                return g.HasEdge(path[n - 1], startVertex);
            }

            int prev = path[pos - 1];
            for (int v = 0; v < n; v++)
            {
                if (used[v]) continue;
                if (!g.HasEdge(prev, v)) continue;

                used[v] = true;
                path[pos] = v;

                if (BacktrackHamilton(g, path, used, pos + 1, startVertex))
                    return true;

                used[v] = false;
            }

            return false;
        }

        // ---------------- Radius / Diameter (неориентированный связный) ----------------
        public static int? Radius(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return null;
            if (g.Directed) return null;
            if (!IsConnected(g)) return null;

            int best = int.MaxValue;
            for (int v = 0; v < g.VertexCount; v++)
            {
                int ecc = Eccentricity(g, v);
                if (ecc < best) best = ecc;
            }
            return best;
        }

        public static int? Diameter(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return null;
            if (g.Directed) return null;
            if (!IsConnected(g)) return null;

            int best = 0;
            for (int v = 0; v < g.VertexCount; v++)
            {
                int ecc = Eccentricity(g, v);
                if (ecc > best) best = ecc;
            }
            return best;
        }

        private static int Eccentricity(Graph g, int start)
        {
            int n = g.VertexCount;
            int[] dist = new int[n];
            for (int i = 0; i < n; i++) dist[i] = -1;

            Queue<int> q = new Queue<int>();
            dist[start] = 0;
            q.Enqueue(start);

            while (q.Count > 0)
            {
                int v = q.Dequeue();
                foreach (int to in g.Neighbors(v).Keys)
                {
                    if (dist[to] != -1) continue;
                    dist[to] = dist[v] + 1;
                    q.Enqueue(to);
                }
            }

            int mx = 0;
            for (int i = 0; i < n; i++)
                if (dist[i] > mx) mx = dist[i];

            return mx;
        }

        // ---------------- Dijkstra ----------------
        public static PathResult Dijkstra(Graph g, int start, int end)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.VertexCount == 0) return new PathResult { Path = null, Distance = double.PositiveInfinity };

            ValidateVertex(g, start);
            ValidateVertex(g, end);

            int n = g.VertexCount;
            double[] dist = new double[n];
            int[] prev = new int[n];
            for (int i = 0; i < n; i++) { dist[i] = double.PositiveInfinity; prev[i] = -1; }

            dist[start] = 0.0;

            var heap = new MinHeap<int>();
            heap.Push(start, 0.0);

            while (heap.Count > 0)
            {
                var item = heap.Pop();
                int v = item.Key;
                double d = item.Value;

                if (d > dist[v]) continue;
                if (v == end) break;

                foreach (var e in g.Neighbors(v).Values)
                {
                    double nd = d + e.Weight;
                    if (nd < dist[e.To])
                    {
                        dist[e.To] = nd;
                        prev[e.To] = v;
                        heap.Push(e.To, nd);
                    }
                }
            }

            if (double.IsInfinity(dist[end]))
                return new PathResult { Path = null, Distance = double.PositiveInfinity };

            List<int> path = new List<int>();
            for (int cur = end; cur != -1; cur = prev[cur]) path.Add(cur);
            path.Reverse();

            return new PathResult { Path = path, Distance = dist[end] };
        }

        // ---------------- Kruskal MST ----------------
        public static MstResult KruskalMst(Graph g)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (g.Directed) throw new ArgumentException("KruskalMst применим только к неориентированным графам.");

            List<Edge> edges = g.GetEdgeList(true, true);
            edges.Sort((a, b) => a.Weight.CompareTo(b.Weight));

            var dsu = new DisjointSetUnion(g.VertexCount);
            List<Edge> mst = new List<Edge>();
            double total = 0.0;

            foreach (var e in edges)
            {
                if (dsu.Union(e.From, e.To))
                {
                    mst.Add(e.Clone());
                    total += e.Weight;
                    if (mst.Count == g.VertexCount - 1) break;
                }
            }

            return new MstResult { Edges = mst, TotalWeight = total };
        }

        // ---------------- Max Flow (Edmonds–Karp) ----------------
        public static MaxFlowResult MaxFlowEdmondsKarp(Graph g, int source, int sink)
        {
            if (g == null) throw new ArgumentNullException(nameof(g));
            if (!g.Directed) throw new ArgumentException("MaxFlow требует ориентированный граф.");

            ValidateVertex(g, source);
            ValidateVertex(g, sink);

            int n = g.VertexCount;
            int[,] cap = new int[n, n];
            int[,] flow = new int[n, n];

            for (int u = 0; u < n; u++)
                foreach (var e in g.Neighbors(u).Values)
                    cap[e.From, e.To] = e.Capacity;

            int maxFlow = 0;
            int[] parent = new int[n];

            while (BfsResidual(cap, flow, source, sink, parent))
            {
                int add = int.MaxValue;
                for (int v = sink; v != source; v = parent[v])
                {
                    int u = parent[v];
                    add = Math.Min(add, cap[u, v] - flow[u, v]);
                }

                for (int v = sink; v != source; v = parent[v])
                {
                    int u = parent[v];
                    flow[u, v] += add;
                    flow[v, u] -= add;
                }

                maxFlow += add;
            }

            // MinCut (S-side) после maxflow: достижимые из source по остаточной сети
            bool[] vis = new bool[n];
            Queue<int> q = new Queue<int>();
            vis[source] = true;
            q.Enqueue(source);

            while (q.Count > 0)
            {
                int u = q.Dequeue();
                for (int v = 0; v < n; v++)
                {
                    int residual = cap[u, v] - flow[u, v];
                    if (!vis[v] && residual > 0)
                    {
                        vis[v] = true;
                        q.Enqueue(v);
                    }
                }
            }

            var S = new HashSet<int>();
            var T = new HashSet<int>();
            for (int i = 0; i < n; i++)
            {
                if (vis[i]) S.Add(i);
                else T.Add(i);
            }

            return new MaxFlowResult
            {
                Value = maxFlow,
                SourceSide = S,
                SinkSide = T
            };
        }

        private static bool BfsResidual(int[,] cap, int[,] flow, int s, int t, int[] parent)
        {
            int n = cap.GetLength(0);
            for (int i = 0; i < n; i++) parent[i] = -1;

            bool[] visited = new bool[n];
            Queue<int> q = new Queue<int>();
            visited[s] = true;
            q.Enqueue(s);

            while (q.Count > 0)
            {
                int u = q.Dequeue();
                for (int v = 0; v < n; v++)
                {
                    int residual = cap[u, v] - flow[u, v];
                    if (!visited[v] && residual > 0)
                    {
                        visited[v] = true;
                        parent[v] = u;
                        if (v == t) return true;
                        q.Enqueue(v);
                    }
                }
            }

            return false;
        }

        // ---------------- Wrappers: Algebra + Isomorphism + Subgraph ----------------
        public static Graph Union(Graph a, Graph b) => GraphAlgebra.Union(a, b);
        public static Graph Intersection(Graph a, Graph b) => GraphAlgebra.Intersection(a, b);
        public static Graph Composition(Graph a, Graph b) => GraphAlgebra.Composition(a, b);
        public static Graph Complement(Graph g) => GraphAlgebra.Complement(g);
        public static bool IsIsomorphic(Graph g1, Graph g2) => GraphIsomorphism.IsIsomorphic(g1, g2);
        public static bool IsSubgraph(Graph big, Graph small) => GraphSubgraph.IsSubgraph(big, small);

        private static void ValidateVertex(Graph g, int v)
        {
            if (v < 0 || v >= g.VertexCount)
                throw new ArgumentOutOfRangeException(nameof(v));
        }
    }
}
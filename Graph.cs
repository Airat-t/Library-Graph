using MyLibrary;
using System;
using System.Collections.Generic;

namespace MyLibrary
{
    public sealed class Graph
    {
        // Список смежности: для каждой вершины словарь (to → Edge)
        private List<Dictionary<int, Edge>> _adj;

        // Количество вершин
        public int VertexCount { get; private set; }

        // Ориентированный ли граф
        public bool Directed { get; private set; }

        // Разрешены ли кратные рёбра
        public bool AllowMultiEdges { get; private set; }

        // Конструктор графа с параметрами
        public Graph(int vertexCount, bool directed, bool allowMultiEdges)
        {
            if (vertexCount < 0)
                throw new ArgumentOutOfRangeException(nameof(vertexCount));

            VertexCount = vertexCount;
            Directed = directed;
            AllowMultiEdges = allowMultiEdges;

            _adj = new List<Dictionary<int, Edge>>(vertexCount);
            for (int i = 0; i < vertexCount; i++)
                _adj.Add(new Dictionary<int, Edge>());
        }

        // Конструктор простого неориентированного графа
        public Graph(int vertexCount) : this(vertexCount, false, false) { }

        // Получить соседей вершины v
        public IDictionary<int, Edge> Neighbors(int v)
        {
            ValidateVertex(v);
            return _adj[v];
        }

        // Добавить новую вершину
        public void AddVertex()
        {
            _adj.Add(new Dictionary<int, Edge>());
            VertexCount++;
        }

        // Удалить вершину и все связанные с ней рёбра
        public void RemoveVertex(int v)
        {
            ValidateVertex(v);

            // Удаляем входящие рёбра
            for (int i = 0; i < VertexCount; i++)
            {
                if (i == v) continue;
                _adj[i].Remove(v);
            }

            // Удаляем вершину
            _adj.RemoveAt(v);
            VertexCount--;

            // Сдвигаем индексы вершин
            for (int from = 0; from < VertexCount; from++)
            {
                var newMap = new Dictionary<int, Edge>();

                foreach (var kv in _adj[from])
                {
                    int to = kv.Key;
                    Edge e = kv.Value;

                    int newTo = (to > v) ? to - 1 : to;
                    newMap[newTo] = new Edge(
                        from,
                        newTo,
                        e.Weight,
                        e.Capacity,
                        e.Multiplicity
                    );
                }

                _adj[from] = newMap;
            }
        }

        // Добавить ребро u → v с весом
        public void AddEdge(int u, int v, double weight)
        {
            AddEdge(u, v, weight, 0, 1);
        }

        // Добавить ребро с весом, capacity и кратностью
        public void AddEdge(int u, int v, double weight, int capacity, int multiplicity)
        {
            ValidateVertex(u);
            ValidateVertex(v);

            if (multiplicity < 1) multiplicity = 1;

            AddEdgeOneWay(u, v, weight, capacity, multiplicity);

            if (!Directed && u != v)
                AddEdgeOneWay(v, u, weight, capacity, multiplicity);
        }

        // Удалить одно ребро u → v
        public void RemoveEdge(int u, int v)
        {
            RemoveEdge(u, v, 1);
        }

        // Удалить ребро с учётом кратности
        public void RemoveEdge(int u, int v, int multiplicity)
        {
            ValidateVertex(u);
            ValidateVertex(v);

            if (multiplicity < 1) multiplicity = 1;

            RemoveEdgeOneWay(u, v, multiplicity);

            if (!Directed && u != v)
                RemoveEdgeOneWay(v, u, multiplicity);
        }

        // Проверить наличие ребра u → v
        public bool HasEdge(int u, int v)
        {
            ValidateVertex(u);
            ValidateVertex(v);
            return _adj[u].ContainsKey(v);
        }

        // Степень вершины (с учётом кратности)
        public int Degree(int v)
        {
            ValidateVertex(v);
            int sum = 0;
            foreach (var e in _adj[v].Values)
                sum += e.Multiplicity;
            return sum;
        }

        // Входящая степень вершины (для ориентированного графа)
        public int InDegree(int v)
        {
            ValidateVertex(v);
            if (!Directed) return Degree(v);

            int sum = 0;
            for (int u = 0; u < VertexCount; u++)
            {
                if (_adj[u].TryGetValue(v, out var e))
                    sum += e.Multiplicity;
            }
            return sum;
        }

        // Исходящая степень вершины
        public int OutDegree(int v)
        {
            return Degree(v);
        }

        // Матрица смежности (значения = кратность рёбер)
        public int[,] ToAdjacencyMatrixCounts()
        {
            int[,] m = new int[VertexCount, VertexCount];

            for (int u = 0; u < VertexCount; u++)
                foreach (var kv in _adj[u])
                    m[u, kv.Key] = kv.Value.Multiplicity;

            return m;
        }

        // Матрица инцидентности (V × E)
        public int[,] ToIncidenceMatrix()
        {
            var edges = GetEdgeList(true, true);
            int[,] inc = new int[VertexCount, edges.Count];

            for (int i = 0; i < edges.Count; i++)
            {
                var e = edges[i];
                if (Directed)
                {
                    inc[e.From, i] = -1;
                    inc[e.To, i] = 1;
                }
                else
                {
                    inc[e.From, i] = 1;
                    inc[e.To, i] = 1;
                }
            }
            return inc;
        }

        // Граф с обращёнными рёбрами
        public Graph ReverseEdges()
        {
            if (!Directed) return Clone();

            Graph g = new Graph(VertexCount, true, AllowMultiEdges);
            foreach (var edges in _adj)
                foreach (var e in edges.Values)
                    g.AddEdge(e.To, e.From, e.Weight, e.Capacity, e.Multiplicity);

            return g;
        }

        // Полная копия графа
        public Graph Clone()
        {
            Graph g = new Graph(VertexCount, Directed, AllowMultiEdges);
            foreach (var edges in _adj)
                foreach (var e in edges.Values)
                    g.AddEdge(e.From, e.To, e.Weight, e.Capacity, e.Multiplicity);

            return g;
        }

        // Получить список рёбер графа
        public List<Edge> GetEdgeList(bool expandMultiplicity, bool uniqueUndirected)
        {
            List<Edge> list = new List<Edge>();

            for (int u = 0; u < VertexCount; u++)
            {
                foreach (var e in _adj[u].Values)
                {
                    if (!Directed && uniqueUndirected && e.From > e.To)
                        continue;

                    if (!expandMultiplicity)
                        list.Add(e.Clone());
                    else
                        for (int k = 0; k < e.Multiplicity; k++)
                            list.Add(new Edge(e.From, e.To, e.Weight, e.Capacity, 1));
                }
            }
            return list;
        }

        // Создать граф по матрице смежности
        public static Graph FromAdjacencyMatrixCounts(int[,] matrix, bool directed)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("Матрица должна быть квадратной");

            Graph g = new Graph(n, directed, true);

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (matrix[i, j] > 0)
                        g.AddEdge(i, j, 1.0, 0, matrix[i, j]);

            return g;
        }

        // Добавить ориентированное ребро u → v
        private void AddEdgeOneWay(int u, int v, double weight, int capacity, int multiplicity)
        {
            if (_adj[u].TryGetValue(v, out var e))
            {
                if (!AllowMultiEdges)
                {
                    e.Weight = weight;
                    e.Capacity = capacity;
                    e.Multiplicity = 1;
                }
                else
                {
                    e.Multiplicity += multiplicity;
                    e.Weight = weight;
                    e.Capacity = capacity;
                }
            }
            else
            {
                _adj[u][v] = new Edge(
                    u, v, weight, capacity,
                    AllowMultiEdges ? multiplicity : 1
                );
            }
        }

        // Удалить ориентированное ребро u → v
        private void RemoveEdgeOneWay(int u, int v, int multiplicity)
        {
            if (!_adj[u].TryGetValue(v, out var e)) return;

            if (!AllowMultiEdges || e.Multiplicity <= multiplicity)
                _adj[u].Remove(v);
            else
                e.Multiplicity -= multiplicity;
        }

        // Проверка корректности индекса вершины
        private void ValidateVertex(int v)
        {
            if (v < 0 || v >= VertexCount)
                throw new ArgumentOutOfRangeException(nameof(v));
        }
    }
}
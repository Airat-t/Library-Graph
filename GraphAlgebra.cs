using MyLibrary;
using System;

namespace MyLibrary
{
    // Алгебраические операции над графами
    public static class GraphAlgebra
    {
        // Объединение графов:
        // для каждого ребра берётся max(кратность)
        // Требование: одинаковое число вершин и одинаковая направленность
        public static Graph Union(Graph a, Graph b)
        {
            ValidateSameTypeAndSize(a, b);

            int n = a.VertexCount;
            var A = a.ToAdjacencyMatrixCounts();
            var B = b.ToAdjacencyMatrixCounts();

            var res = new Graph(n, a.Directed, allowMultiEdges: true);

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    int c = Math.Max(A[i, j], B[i, j]);
                    if (c > 0)
                        res.AddEdge(i, j, weight: 1.0, capacity: 0, multiplicity: c);
                }

            return res;
        }

        // Пересечение графов:
        // для каждого ребра берётся min(кратность)
        // Требование: одинаковое число вершин и одинаковая направленность
        public static Graph Intersection(Graph a, Graph b)
        {
            ValidateSameTypeAndSize(a, b);

            int n = a.VertexCount;
            var A = a.ToAdjacencyMatrixCounts();
            var B = b.ToAdjacencyMatrixCounts();

            var res = new Graph(n, a.Directed, allowMultiEdges: true);

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    int c = Math.Min(A[i, j], B[i, j]);
                    if (c > 0)
                        res.AddEdge(i, j, weight: 1.0, capacity: 0, multiplicity: c);
                }

            return res;
        }

        // Композиция графов (композиция отношений):
        // (A ∘ B)[i,k] существует, если найдётся j:
        // A[i,j] > 0 и B[j,k] > 0
        // Кратность в результате равна 1 (булева композиция)
        // Требование: одинаковое число вершин и одинаковая направленность
        public static Graph Composition(Graph a, Graph b)
        {
            ValidateSameTypeAndSize(a, b);

            int n = a.VertexCount;
            var A = a.ToAdjacencyMatrixCounts();
            var B = b.ToAdjacencyMatrixCounts();

            var res = new Graph(n, a.Directed, allowMultiEdges: false);

            for (int i = 0; i < n; i++)
                for (int k = 0; k < n; k++)
                {
                    bool exists = false;
                    for (int j = 0; j < n; j++)
                    {
                        if (A[i, j] > 0 && B[j, k] > 0)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                        res.AddEdge(i, k, 1.0);
                }

            return res;
        }

        // Дополнение графа:
        // для всех i != j, если ребра i → j нет,
        // то в дополнении оно есть (кратность 1)
        // Петли (i == j) не добавляются
        public static Graph Complement(Graph g)
        {
            int n = g.VertexCount;
            var A = g.ToAdjacencyMatrixCounts();

            var res = new Graph(n, g.Directed, allowMultiEdges: false);

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue; // без петель
                    if (A[i, j] == 0)
                        res.AddEdge(i, j, 1.0);
                }

            return res;
        }

        // Проверка, что графы одного типа и размера
        private static void ValidateSameTypeAndSize(Graph a, Graph b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException();

            if (a.VertexCount != b.VertexCount)
                throw new ArgumentException("Графы должны иметь одинаковое число вершин.");

            if (a.Directed != b.Directed)
                throw new ArgumentException("Графы должны иметь одинаковую направленность (directed).");
        }
    }
}
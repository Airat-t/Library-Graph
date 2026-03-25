using MyLibrary;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyLibrary
{
    // Проверка изоморфизма графов (перебор с отсечениями)
    // Подходит для учебных/небольших графов
    // Учитывает кратность рёбер через матрицу смежности counts
    public static class GraphIsomorphism
    {
        // Проверка, являются ли два графа изоморфными
        public static bool IsIsomorphic(Graph g1, Graph g2)
        {
            // Базовые проверки
            if (g1 == null || g2 == null) throw new ArgumentNullException();
            if (g1.VertexCount != g2.VertexCount) return false;
            if (g1.Directed != g2.Directed) return false;

            int n = g1.VertexCount;

            // Матрицы смежности (значения = кратность ребра)
            var A = g1.ToAdjacencyMatrixCounts();
            var B = g2.ToAdjacencyMatrixCounts();

            // Быстрая проверка: совпадение степенных последовательностей
            if (!DegreeSignatureEqual(g1, g2)) return false;

            // Для каждой вершины строим "сигнатуру" (для отбора кандидатов)
            // неориентированный: degree
            // ориентированный: (inDegree, outDegree)
            var sig1 = BuildVertexSignatures(g1);
            var sig2 = BuildVertexSignatures(g2);

            // candidates[v] — список вершин u из g2, которые подходят вершине v из g1 по сигнатуре
            var candidates = new List<int>[n];
            for (int v = 0; v < n; v++)
            {
                candidates[v] = new List<int>();

                for (int u = 0; u < n; u++)
                    if (sig1[v] == sig2[u])
                        candidates[v].Add(u);

                // Если для вершины v нет ни одного кандидата — изоморфизма нет
                if (candidates[v].Count == 0) return false;
            }

            // Выбираем порядок перебора: сначала вершины с минимальным числом кандидатов
            // (ускоряет бэктрекинг)
            int[] order = Enumerable.Range(0, n)
                .OrderBy(v => candidates[v].Count)
                .ToArray();

            // map[v] = u означает: вершина v из g1 сопоставлена вершине u из g2
            int[] map = new int[n];
            for (int i = 0; i < n; i++) map[i] = -1;

            // used[u] = true означает: вершина u из g2 уже занята в сопоставлении
            bool[] used = new bool[n];

            // Рекурсивный перебор сопоставления вершин (бэктрекинг)
            bool Backtrack(int idx)
            {
                // Если сопоставили все вершины — нашли изоморфизм
                if (idx == n) return true;

                int v = order[idx];

                // Пробуем сопоставить v с каждым подходящим кандидатом u
                foreach (int u in candidates[v])
                {
                    if (used[u]) continue;

                    // Проверяем, что новое сопоставление не противоречит уже назначенным
                    if (!CompatiblePartial(A, B, map, v, u)) continue;

                    // Назначаем
                    map[v] = u;
                    used[u] = true;

                    // Идём глубже
                    if (Backtrack(idx + 1)) return true;

                    // Откат
                    used[u] = false;
                    map[v] = -1;
                }

                return false;
            }

            return Backtrack(0);
        }

        // Проверка совместимости частичного сопоставления:
        // если ранее вершины x уже сопоставлены, то ребра (v -> x) и (x -> v)
        // должны совпадать по кратности с (u -> map[x]) и (map[x] -> u)
        private static bool CompatiblePartial(int[,] A, int[,] B, int[] map, int v, int u)
        {
            int n = map.Length;

            // Для всех уже назначенных x проверяем совпадение рёбер/кратностей
            for (int x = 0; x < n; x++)
            {
                int mx = map[x];
                if (mx == -1) continue;

                if (A[v, x] != B[u, mx]) return false;
                if (A[x, v] != B[mx, u]) return false;
            }

            // Проверка петель (v,v) и (u,u)
            if (A[v, v] != B[u, u]) return false;

            return true;
        }

        // Быстрая проверка равенства "степенной подписи":
        // - для неориентированного: отсортированные степени
        // - для ориентированного: отсортированные пары (inDegree, outDegree)
        private static bool DegreeSignatureEqual(Graph g1, Graph g2)
        {
            int n = g1.VertexCount;

            if (!g1.Directed)
            {
                var d1 = new int[n];
                var d2 = new int[n];

                for (int i = 0; i < n; i++)
                {
                    d1[i] = g1.Degree(i);
                    d2[i] = g2.Degree(i);
                }

                Array.Sort(d1);
                Array.Sort(d2);

                for (int i = 0; i < n; i++)
                    if (d1[i] != d2[i]) return false;

                return true;
            }
            else
            {
                var s1 = new Tuple<int, int>[n];
                var s2 = new Tuple<int, int>[n];

                for (int i = 0; i < n; i++)
                {
                    s1[i] = Tuple.Create(g1.InDegree(i), g1.OutDegree(i));
                    s2[i] = Tuple.Create(g2.InDegree(i), g2.OutDegree(i));
                }

                Array.Sort(s1, (a, b) =>
                    a.Item1 != b.Item1 ? a.Item1.CompareTo(b.Item1) : a.Item2.CompareTo(b.Item2));

                Array.Sort(s2, (a, b) =>
                    a.Item1 != b.Item1 ? a.Item1.CompareTo(b.Item1) : a.Item2.CompareTo(b.Item2));

                for (int i = 0; i < n; i++)
                    if (s1[i].Item1 != s2[i].Item1 || s1[i].Item2 != s2[i].Item2) return false;

                return true;
            }
        }

        // Сигнатуры вершин для отбора кандидатов:
        // - неориентированный: "d:<degree>"
        // - ориентированный: "in:<inDegree>|out:<outDegree>"
        private static string[] BuildVertexSignatures(Graph g)
        {
            int n = g.VertexCount;
            var sig = new string[n];

            if (!g.Directed)
            {
                for (int i = 0; i < n; i++)
                    sig[i] = "d:" + g.Degree(i);
            }
            else
            {
                for (int i = 0; i < n; i++)
                    sig[i] = "in:" + g.InDegree(i) + "|out:" + g.OutDegree(i);
            }

            return sig;
        }
    }
}
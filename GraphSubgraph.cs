using System;
using System.Collections.Generic;
using System.Linq;

namespace MyLibrary
{
    public static class GraphSubgraph
    {
        /// <summary>
        /// Проверка: является ли small подграфом big (существует вложение вершин).
        /// Рёбра сравниваются по факту существования (вес игнорируется).
        /// </summary>
        public static bool IsSubgraph(Graph big, Graph small)
        {
            if (big == null) throw new ArgumentNullException(nameof(big));
            if (small == null) throw new ArgumentNullException(nameof(small));

            if (small.VertexCount == 0) return true;
            if (small.VertexCount > big.VertexCount) return false;

            // для корректности: должны совпадать “типовые” свойства
            if (big.Directed != small.Directed) return false;

            int nB = big.VertexCount;
            int nS = small.VertexCount;

            // степени как быстрый фильтр
            int[] degB = Enumerable.Range(0, nB).Select(v => big.Degree(v)).ToArray();
            int[] degS = Enumerable.Range(0, nS).Select(v => small.Degree(v)).ToArray();

            // порядок перебора вершин малого графа: по убыванию степени (ускоряет)
            int[] orderS = Enumerable.Range(0, nS)
                                     .OrderByDescending(v => degS[v])
                                     .ToArray();

            int[] mapS2B = Enumerable.Repeat(-1, nS).ToArray();
            bool[] usedB = new bool[nB];

            bool Dfs(int idx)
            {
                if (idx == nS) return true;

                int s = orderS[idx];

                // кандидаты в big: вершины, которые ещё не использованы и по степени подходят
                for (int b = 0; b < nB; b++)
                {
                    if (usedB[b]) continue;
                    if (degB[b] < degS[s]) continue;

                    // проверяем совместимость с уже сопоставленными вершинами
                    bool ok = true;
                    for (int j = 0; j < idx; j++)
                    {
                        int s2 = orderS[j];
                        int b2 = mapS2B[s2];

                        // если в small есть ребро s-s2, то в big должно быть ребро b-b2
                        if (small.HasEdge(s, s2))
                        {
                            if (!big.HasEdge(b, b2)) { ok = false; break; }
                        }

                        // если ориентированный: проверяем направление тоже
                        if (small.Directed)
                        {
                            if (small.HasEdge(s2, s))
                            {
                                if (!big.HasEdge(b2, b)) { ok = false; break; }
                            }
                        }
                    }

                    if (!ok) continue;

                    // пробуем назначить
                    mapS2B[s] = b;
                    usedB[b] = true;

                    if (Dfs(idx + 1)) return true;

                    // откат
                    usedB[b] = false;
                    mapS2B[s] = -1;
                }

                return false;
            }

            return Dfs(0);
        }
    }
}
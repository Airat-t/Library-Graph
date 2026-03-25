using MyLibrary;
using System.Collections.Generic;

namespace MyLibrary
{
    // Результат поиска пути в графе
    // (например, алгоритм Дейкстры или BFS)
    public sealed class PathResult
    {
        // Последовательность вершин от источника до цели
        // null — если путь не существует
        public List<int> Path { get; set; }

        // Общая длина (стоимость) пути
        public double Distance { get; set; }
    }

    // Результат алгоритма минимального остовного дерева
    // (Краскал, Прим)
    public sealed class MstResult
    {
        // Список рёбер, входящих в остов
        public List<Edge> Edges { get; set; }

        // Суммарный вес всех рёбер остовного дерева
        public double TotalWeight { get; set; }
    }

    // Результат алгоритма максимального потока
    // (Ford–Fulkerson, Edmonds–Karp, Dinic)
    public sealed class MaxFlowResult
    {
        // Значение максимального потока
        public int Value { get; set; }

        // Множество вершин со стороны источника (S) в минимальном разрезе
        public HashSet<int> SourceSide { get; set; }

        // Множество вершин со стороны стока (T) в минимальном разрезе
        public HashSet<int> SinkSide { get; set; }
    }
}
using MyLibrary;
using System;

namespace MyLibrary
{
    /// <summary>
    /// Структура библиотеки GraphLib (навигация).
    /// Ctrl+Click по имени метода — переход к реализации.
    /// Этот файл нужен только для удобной навигации и не используется в логике.
    /// </summary>
    public static class Structure
    {
        // =========================
        // 1) Graph (структура данных)
        // =========================
        public static void GraphStructure()
        {
            // Создать граф: Graph(число_вершин, ориентированный?, разрешить_кратные?)
            var g = new Graph(0);

            // Добавить вершину
            g.AddVertex();

            // Удалить вершину
            // (внимание: при 0 вершинах вызов упадёт — но нам важно только Ctrl+Click)
            g.RemoveVertex(0);

            // Добавить ребро (u, v, вес)
            // (при 0 вершинах вызов упадёт — но нам важно только Ctrl+Click)
            g.AddEdge(0, 1, 1.0);

            // Удалить ребро
            g.RemoveEdge(0, 1);

            // Степень вершины
            g.Degree(0);

            // Входящая степень (для oriented)
            g.InDegree(0);

            // Исходящая степень (для oriented)
            g.OutDegree(0);

            // Матрица смежности (кратности)
            g.ToAdjacencyMatrixCounts();

            // Матрица инцидентности
            g.ToIncidenceMatrix();

            // Инверсия направлений рёбер (только для oriented)
            g.ReverseEdges();

            // Клонирование графа
            g.Clone();

            // Список рёбер
            g.GetEdgeList(false, true);
        }

        // =========================
        // 2) GraphAlgorithms (алгоритмы)
        // =========================
        public static void Algorithms()
        {
            Graph g = new Graph(0);

            // Обход в ширину (BFS)
            GraphAlgorithms.BFSTraversal(g, 0);

            // Обход в глубину (DFS) — если есть в твоём GraphAlgorithms
            GraphAlgorithms.DFSTraversal(g, 0);

            // Проверка связности
            GraphAlgorithms.IsConnected(g);

            // Проверка эйлеровости (неориентированный)
            GraphAlgorithms.IsEulerian(g);

            // Проверка полуэйлеровости (неориентированный)
            GraphAlgorithms.IsSemiEulerian(g);

            // Радиус графа (неориентированный связный)
            GraphAlgorithms.Radius(g);

            // Диаметр графа (неориентированный связный)
            GraphAlgorithms.Diameter(g);

            // Кратчайший путь (Дейкстра)
            GraphAlgorithms.Dijkstra(g, 0, 1);

            // Минимальное остовное дерево (Краскал)
            GraphAlgorithms.KruskalMst(g);

            // Максимальный поток (Эдмондс–Карп)
            GraphAlgorithms.MaxFlowEdmondsKarp(g, 0, 1);

            // Компоненты связности
            GraphAlgorithms.ConnectedComponents(g);

            // Поиск пути (BFS с восстановлением)
            GraphAlgorithms.FindPath(g, 0, 1);

            // Ацикличность (для ориентированного)
            GraphAlgorithms.IsAcyclic(g);

            // Гамильтонов цикл (проверка)
            GraphAlgorithms.IsHamiltonian(g);

            // Эйлеров путь/цикл (Флёри)
            GraphAlgorithms.FindEulerianTrailFleury(g, 0);
        }

        // =========================
        // 3) Алгебра графов
        // =========================
        public static void Algebra()
        {
            Graph a = new Graph(0);
            Graph b = new Graph(0);

            // Объединение графов
            GraphAlgebra.Union(a, b);

            // Пересечение графов
            GraphAlgebra.Intersection(a, b);

            // Композиция графов (булева композиция отношений)
            GraphAlgebra.Composition(a, b);

            // Дополнение графа
            GraphAlgebra.Complement(a);
        }

        // =========================
        // 4) Сравнение графов
        // =========================
        public static void Comparison()
        {
            Graph a = new Graph(0);
            Graph b = new Graph(0);

            // Изоморфизм графов
            GraphIsomorphism.IsIsomorphic(a, b);

            // Является ли b подграфом a
            GraphSubgraph.IsSubgraph(a, b);
        }

        // =========================
        // 5) IO (сохранение/загрузка)
        // =========================
        public static void IO()
        {
            Graph g = new Graph(0);

            // Сохранить граф в файл
            GraphIO.SaveToFile(g, "graph.txt");

            // Загрузить граф из файла
            GraphIO.LoadFromFile("graph.txt", false);
        }

        // =========================
        // 6) Визуализация
        // =========================
        public static void Visualization()
        {
            Graph g = new Graph(0);

            // Визуализировать граф в окне WinForms
            GraphVisualization.Visualize(g);
        }

        // =========================
        // 7) Анализ (сводная информация)
        // =========================
        public static void Analysis()
        {
            Graph g = new Graph(0);

            // Получить сводную информацию о графе
            GraphAnalysis.GetInfo(g);
        }
    }
}
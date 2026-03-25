using MyLibrary;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace MyLibrary
{
    // Ввод/вывод графа: сохранение в файл и загрузка из файла
    // Формат файла:
    // v:nb1,nb2,nb3
    // где v — вершина, nb* — список её соседей (через запятую)
    public static class GraphIO
    {
        // Сохранить граф в текстовый файл (формат списка смежности)
        public static void SaveToFile(Graph g, string filename)
        {
            var sb = new StringBuilder();

            // Для каждой вершины записываем: v:соседи
            for (int v = 0; v < g.VertexCount; v++)
            {
                // Берём соседей вершины v, сортируем для красивого/стабильного вывода
                var neighbors = g.Neighbors(v).Keys.OrderBy(x => x).ToArray();

                sb.Append(v);
                sb.Append(':');
                sb.Append(string.Join(",", neighbors));
                sb.AppendLine();
            }

            // Записываем весь текст в файл в UTF-8
            File.WriteAllText(filename, sb.ToString(), Encoding.UTF8);
        }

        // Загрузить граф из текстового файла (формат списка смежности)
        // directed задаёт, ориентированный граф или нет
        public static Graph LoadFromFile(string filename, bool directed)
        {
            // Читаем строки, убираем пустые/пробельные
            var lines = File.ReadAllLines(filename, Encoding.UTF8)
                            .Where(l => !string.IsNullOrWhiteSpace(l))
                            .ToArray();

            int maxV = -1;

            // 1) Первый проход: определить максимальный индекс вершины
            // (чтобы понять, сколько вершин создать)
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                int colon = line.IndexOf(':');
                if (colon < 0)
                    throw new ArgumentException("Неверный формат (нет ':'): " + line);

                // Считываем номер вершины слева от ':'
                int v = int.Parse(line.Substring(0, colon).Trim());
                maxV = Math.Max(maxV, v);

                // Считываем список соседей справа от ':'
                string rest = line.Substring(colon + 1).Trim();
                if (rest.Length > 0)
                {
                    var parts = rest.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var p in parts)
                    {
                        int nb = int.Parse(p.Trim());
                        maxV = Math.Max(maxV, nb);
                    }
                }
            }

            // Создаём граф: число вершин = maxV + 1
            // allowMultiEdges = false, потому что файл хранит только факт соседства
            var g = new Graph(maxV + 1, directed, false);

            // 2) Второй проход: добавить рёбра
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                int colon = line.IndexOf(':');

                // Вершина v
                int v = int.Parse(line.Substring(0, colon).Trim());

                // Соседи вершины v
                string rest = line.Substring(colon + 1).Trim();
                if (rest.Length == 0) continue;

                var parts = rest.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in parts)
                {
                    int nb = int.Parse(p.Trim());

                    // Добавляем ребро v -> nb с весом 1.0
                    // Если граф неориентированный, внутри AddEdge добавится и обратное ребро
                    g.AddEdge(v, nb, 1.0);
                }
            }

            return g;
        }
    }
}
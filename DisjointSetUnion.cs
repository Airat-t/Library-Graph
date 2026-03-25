namespace MyLibrary
{
    // Система непересекающихся множеств (DSU / Union-Find)
    // Используется для определения, принадлежат ли элементы одному множеству
    public sealed class DisjointSetUnion
    {
        // Массив родителей:
        // parent[x] — родитель элемента x
        private readonly int[] _parent;

        // Ранг (приблизительная высота дерева множества)
        private readonly int[] _rank;

        // Создать DSU для n элементов (0 ... n-1)
        public DisjointSetUnion(int n)
        {
            _parent = new int[n];
            _rank = new int[n];

            // Изначально каждый элемент — отдельное множество
            for (int i = 0; i < n; i++)
                _parent[i] = i;
        }

        // Найти представителя множества элемента x
        // Используется сжатие пути
        public int Find(int x)
        {
            // Если x не является корнем,
            // рекурсивно находим корень и сжимаем путь
            if (_parent[x] != x)
                _parent[x] = Find(_parent[x]);

            return _parent[x];
        }

        // Объединить множества элементов a и b
        // Возвращает false, если они уже в одном множестве
        public bool Union(int a, int b)
        {
            // Находим корни множеств
            int rootA = Find(a);
            int rootB = Find(b);

            // Если корни совпадают — уже одно множество
            if (rootA == rootB)
                return false;

            // Объединяем по рангу
            if (_rank[rootA] < _rank[rootB])
            {
                _parent[rootA] = rootB;
            }
            else if (_rank[rootA] > _rank[rootB])
            {
                _parent[rootB] = rootA;
            }
            else
            {
                // Ранги равны — делаем один корнем и увеличиваем его ранг
                _parent[rootB] = rootA;
                _rank[rootA]++;
            }

            return true;
        }
    }
}
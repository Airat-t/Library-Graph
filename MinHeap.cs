using System;
using System.Collections.Generic;

namespace MyLibrary
{
    // Мини-куча (приоритетная очередь),
    // где элемент с наименьшим приоритетом находится в корне
    internal sealed class MinHeap<T>
    {
        // Внутренний массив кучи: (элемент, приоритет)
        private readonly List<KeyValuePair<T, double>> _a =
            new List<KeyValuePair<T, double>>();

        // Текущее количество элементов в куче
        public int Count
        {
            get { return _a.Count; }
        }

        // Добавить элемент в кучу с заданным приоритетом
        public void Push(T item, double priority)
        {
            _a.Add(new KeyValuePair<T, double>(item, priority));
            SiftUp(_a.Count - 1);
        }

        // Извлечь элемент с минимальным приоритетом
        public KeyValuePair<T, double> Pop()
        {
            if (_a.Count == 0)
                throw new InvalidOperationException("Heap empty");

            // Сохраняем корень
            var root = _a[0];

            // Берём последний элемент
            var last = _a[_a.Count - 1];
            _a.RemoveAt(_a.Count - 1);

            // Перемещаем последний элемент в корень
            // и восстанавливаем свойство кучи
            if (_a.Count > 0)
            {
                _a[0] = last;
                SiftDown(0);
            }

            return root;
        }

        // Поднять элемент вверх по куче (восстановление порядка)
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                // Если порядок не нарушен — выходим
                if (_a[parent].Value <= _a[index].Value)
                    break;

                Swap(parent, index);
                index = parent;
            }
        }

        // Опустить элемент вниз по куче (восстановление порядка)
        private void SiftDown(int index)
        {
            while (true)
            {
                int left = 2 * index + 1;
                int right = 2 * index + 2;
                int min = index;

                // Выбираем минимального из родителя и детей
                if (left < _a.Count && _a[left].Value < _a[min].Value)
                    min = left;

                if (right < _a.Count && _a[right].Value < _a[min].Value)
                    min = right;

                // Если родитель уже минимальный — выходим
                if (min == index)
                    break;

                Swap(index, min);
                index = min;
            }
        }

        // Поменять местами два элемента в массиве
        private void Swap(int i, int j)
        {
            var temp = _a[i];
            _a[i] = _a[j];
            _a[j] = temp;
        }
    }
}
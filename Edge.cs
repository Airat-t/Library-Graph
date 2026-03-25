using System;

namespace MyLibrary
{
    public sealed class Edge
    {
        public int From { get; private set; }
        public int To { get; private set; }

        // Для алгоритмов:
        public double Weight { get; set; }   // Дейкстра, Краскал
        public int Capacity { get; set; }    // MaxFlow
        public int Multiplicity { get; set; } // кратные рёбра

        public Edge(int from, int to, double weight, int capacity, int multiplicity)
        {
            From = from;
            To = to;
            Weight = weight;
            Capacity = capacity;
            Multiplicity = multiplicity < 1 ? 1 : multiplicity;
        }

        public Edge Clone()
        {
            return new Edge(From, To, Weight, Capacity, Multiplicity);
        }
    }
}
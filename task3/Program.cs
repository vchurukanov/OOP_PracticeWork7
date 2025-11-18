using System;

namespace Project3_GenericClass
{
    class GenericMin<T> where T : IComparable<T>
    {
        public T First { get; set; }
        public T Second { get; set; }

        public GenericMin(T a, T b)
        {
            First = a;
            Second = b;
        }

        public T GetMin()
        {
            return First.CompareTo(Second) < 0 ? First : Second;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            GenericMin<int> gm1 = new GenericMin<int>(10, 7);
            Console.WriteLine($"Менше з 10 і 7: {gm1.GetMin()}");

            GenericMin<double> gm2 = new GenericMin<double>(5.6, 9.8);
            Console.WriteLine($"Менше з 5.6 і 9.8: {gm2.GetMin()}");

            Console.ReadKey();
        }
    }
}

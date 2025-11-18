using System;

namespace Project1_Swap
{
    class Program
    {
        static void Swap<T>(ref T lhs, ref T rhs)
        {
            T temp = lhs;
            lhs = rhs;
            rhs = temp;
        }

        static void Main(string[] args)
        {
            double a = 10.5, b = 99.9;
            Console.WriteLine($"До обміну: a={a}, b={b}");
            Swap<double>(ref a, ref b);
            Console.WriteLine($"Після обміну: a={a}, b={b}");

            string s1 = "Hello", s2 = "World";
            Console.WriteLine($"\nДо обміну: s1={s1}, s2={s2}");
            Swap<string>(ref s1, ref s2);
            Console.WriteLine($"Після обміну: s1={s1}, s2={s2}");

            Console.ReadKey();
        }
    }
}

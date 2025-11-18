using System;

namespace Project2_MinMax
{
    class Program
    {
        static T FindMax<T>(T[] array) where T : IComparable<T>
        {
            T max = array[0];
            foreach (T item in array)
                if (item.CompareTo(max) > 0)
                    max = item;
            return max;
        }

        static T FindMin<T>(T[] array) where T : IComparable<T>
        {
            T min = array[0];
            foreach (T item in array)
                if (item.CompareTo(min) < 0)
                    min = item;
            return min;
        }

        static void Main(string[] args)
        {
            int[] intArray = { 10, 3, 25, -5, 7 };
            double[] doubleArray = { 2.5, 1.1, 7.9, -0.4, 3.3 };

            Console.WriteLine($"INT: Min = {FindMin(intArray)}, Max = {FindMax(intArray)}");
            Console.WriteLine($"DOUBLE: Min = {FindMin(doubleArray)}, Max = {FindMax(doubleArray)}");

            Console.ReadKey();
        }
    }
}

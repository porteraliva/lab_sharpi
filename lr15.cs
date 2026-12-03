//Создать программу для вычисления значения выражения log a b
using System;

namespace laba15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Logarithm of n and base b");
            try
            {
                Console.WriteLine("Enter n ");
                int n = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter b ");
                int b = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Solution " + Math.Log(n, b));
            }
            catch
            {
                Console.WriteLine("ERROR");
            }

        }
    }
}

//а) для вычитания целых чисел;
//б) для вычитания комплексных чисел.

using System;
using System.Numerics;

namespace laba2._2
{
     public class Program
    {
        public static void Main(string[] args)
        {
            int i = 1;
            while (i > 0 && i < 3)
            {
                Console.Clear();
                Console.WriteLine("1 integer subtraction\n2 subtraction of complex numbers\n");
                i = int.Parse(Console.ReadLine());
                switch (i)
                {
                    case 1:
                        Console.WriteLine("enter two integer");
                        int a = Convert.ToInt32(Console.ReadLine());
                        int b = Convert.ToInt32(Console.ReadLine());
                        int result1 = a - b;
                        Console.WriteLine($"your finally number is {result1}");
                        break;
                    case 2:
                        Complex c1 = new Complex(4.93, 6);
                        Complex c2 = new Complex(12.5, 9);
                        Console.WriteLine(Complex.Subtract(c1, c2));
                        Console.WriteLine((7.7, 6.92));
                        break;
                }
                Console.ReadLine();
            }
        }
    }
}

//c циклом do while
using System;

namespace zadanie3
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 0.001;
            double curr;
            double sum = 0;
            Console.Write("n=");
            int n = Convert.ToInt32(Console.ReadLine());
            do
            {
                curr = Math.Pow(-1, n + 1) / Math.Pow(2 * n, 3);
                sum += curr;
                n++;
            } while (1 / (Math.Pow(2 * n + 2, 3)) > a);
            Console.Write($"solution:{sum}");
            Console.ReadLine();
        }
       
    }
}



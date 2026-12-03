//Используя многомерные массивы вывести таблицу квадратов натуральных чисел
using System;
using System.Linq;


namespace laba5._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter size of your table ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("\n");
            int[,] Array = new int[n, 10];

            int height = Array.GetLength(0);
            int width = Array.GetLength(1);


            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Array[y, x] = (y * 10 + x) * (y * 10 + x);
                    Console.Write(Array[y, x] + "\t");
                }
                Console.WriteLine();
            }


        }
    }
}



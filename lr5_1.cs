//Задан массив действительных чисел из N элементов (можно заполнять рандомными значениями). 
//Определить количество элементов, значения которых находятся в диапазоне от -100 до +100.
using System;
using System.Linq;


namespace laba5._1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Size of array is ");
            var n = int.Parse(Console.ReadLine());
            var array = new int[n];
            var random = new Random();
            for (var i = 0; i < n; i++)
            {
                Console.WriteLine(array[i] = random.Next(-1000, 1000));

            }
            Console.WriteLine("Numbers ranging from 100 to -100 is {0}", array.Count(array => array > -100 && array < 100));
        }
    }
}

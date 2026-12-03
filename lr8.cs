//Дана строка символов, состоящая из произвольных десятичных чисел, разделенных пробелами.
//Выведите на экран числа этой строки в порядке возрастания их значений. 
using System;

namespace laba8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter numbers separated by spaces ");
            string Numbers = Console.ReadLine();
            string[] StrNumber = Numbers.Split(" ");
            int[] Number = new int[StrNumber.Length];
            for(int i = 0; i < Number.Length; i++)
                Number[i] = Convert.ToInt32(StrNumber[i]);
            int temp;
            for (int i = 0; i < Number.Length - 1; i++)
            {
                for (int j = i + 1; j < Number.Length; j++)
                {
                    if (Number[i] > Number[j])
                    {
                        temp = Number[i];
                        Number[i] = Number[j];
                        Number[j] = temp;
                    }
                }
            }
            for(int i = 0; i < Number.Length; i++)
            {
                Console.Write(Number[i] + " ");
            }
        }
    }
}

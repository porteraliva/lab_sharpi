//Ввести две строки.Сравнить строки и в самой короткой удалить все слова, которые начинаются на строчную букву.
//Вывести полученную строку на экран.
using System;

namespace laba7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter string 1");
            string a1 = Console.ReadLine();
            Console.WriteLine("Enter string 2");
            string a2 = Console.ReadLine(), letters = "aбвгдеёжзийклмнопрстуфхцчшщьыъэюя", result = "";
            string[] words1 = a1.Split(" ");
            string[] words2 = a2.Split(" ");
            if (a1.Length > a2.Length) 
            {
                for (int i = 0; i < words2.Length; i++)
                {
                    if (!letters.Contains(words2[i][0]))
                    {
                        result += words2[i] + " ";
                    }
                }
            }
            else if(a1.Length < a2.Length)
            {
                for (int i = 0; i < words1.Length; i++)
                {
                    if (!letters.Contains(words1[i][0]))
                    {
                        result += words1[i] + " ";
                    }
                }
            }
            else
            {
                for (int i = 0; i < words1.Length; i++)
                {
                    if (!letters.Contains(words1[i][0]))
                    {
                        result += words1[i] + " ";
                    }
                }
                for (int j = 0; j < words2.Length; j++)
                {
                    if (!letters.Contains(words2[j][0]))
                    {
                        result += words2[j] + " ";
                    }
                }
            }
            Console.WriteLine(result);
        }
    }
}

using System;
using System.IO;

namespace laba19
{
    class Program
    {
        static void Main(string[] args)
        {
            using (StreamReader sr = new StreamReader("TextFile1.txt"))
            {
                string numbers = sr.ReadLine();
                foreach (var number in numbers.Split())
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}

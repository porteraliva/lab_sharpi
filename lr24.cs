using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR24
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter dish");
            string message = Console.ReadLine();
            SolarSystem<string> mes = new SolarSystem<string>(message);
            string a = mes.dish;
            List<string> way = new List<string>(10) { a };
            Console.WriteLine("1 - add dish\n2 - delete dish\n3 - search dish\n4 - delete all dishes\n5 - exit");
            int i;
            string word;
            while (true)
            {
                Console.Write("Choose the one number from list ");
                try
                {
                    i = Int32.Parse(Console.ReadLine());
                    if (i == 1)
                    {
                        Console.Write("Enter dish ");
                        word = Console.ReadLine();
                        way.Add(word);
                        foreach (var item in way)
                        {
                            Console.Write(item + " ");
                        }
                        Console.WriteLine();
                    }
                    else if (i == 2)
                    {
                        Console.Write("Enter dish ");
                        word = Console.ReadLine();
                        way.Remove(word);
                        foreach (var item in way)
                        {
                            Console.Write(item + " ");
                        }
                        Console.WriteLine();
                    }
                    else if (i == 3)
                    {
                        Console.WriteLine("Enter dish ");
                        word = Console.ReadLine();
                        if (way.Contains(word) == true)
                        {
                            Console.WriteLine($"Dish {word} on the list");
                        }
                        else
                        {
                            Console.WriteLine($"Dish {word} not listed");
                        }
                        foreach (var item in way)
                        {
                            Console.Write(item + " ");
                        }
                        Console.WriteLine();
                    }
                    else if (i == 4)
                    {
                        way.Clear();
                        foreach (var item in way)
                        {
                            Console.Write(item + " ");
                        }
                        Console.WriteLine();
                    }
                    else if (i == 5)
                    {
                        break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("ENTER NUMBER");
                }
            }
        }
    }
    class SolarSystem<Z>
    {
        public Z dish { get; set; }
        public SolarSystem(Z dish)
        {
            this.dish = dish;
        }
        ~SolarSystem()
        {
            Console.WriteLine("Memory clearing completed");
        }
    }
}

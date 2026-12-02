using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie1
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, r;
            Console.Write("a = ");
            a = double.Parse(Console.ReadLine()); 
            Console.Write("r = ");
            r = double.Parse(Console.ReadLine()); 
            Console.WriteLine(r >= a / 2 ? "true" : "false");
        }
    }
}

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
            double a = double.Parse(Console.ReadLine()),
            r = double.Parse(Console.ReadLine());
            Console.WriteLine(r <= a / 2 ? "True" : "False");
        }
    }
}

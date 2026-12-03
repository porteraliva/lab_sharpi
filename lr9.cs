//Напишите регулярное выражения для проверки строки на: IP - адрес(v6)
using System;
using System.Text.RegularExpressions;

namespace laba9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter IP adress v6: ");
            string ip = Console.ReadLine();
            if (Regex.IsMatch(ip, @"(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}"))
            {
                ip = Convert.ToString(Regex.Match(ip, @"(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}:(\d|[A-F]|[a-f]){4}"));
                Console.WriteLine(ip);
            }
            else
            {
                Console.WriteLine("ERROR");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba18
{
    class Iron
    {
        public event Message Notify;
        public void DescriptionIron(string firm, string doi, string series)
        {
            Notify?.Invoke($"Firm of Iron {firm}\nDate of issue of Iron {doi}\nRelease series of Iron {series}");
        }
    }

    class Fridge
    {
        public event Message Notify;
        public void DescriptionFridge(string firm, string doi, string series)
        {
            Notify?.Invoke($"Firm of Fridge {firm}\nDate of issue of Fridge {doi}\nRelease series of Fridge {series}");
        }
    }

    class Microwave
    {
        public event Message Notify;
        public void DescriptionMicrowave(string firm, string doi, string series)
        {
            Notify?.Invoke($"Firm of Microwave {firm}\nDate of issue of Microwave {doi}\nRelease series of Microwave {series}");
        }
    }

    class Oven
    {
        public event Message Notify;
        public void DescriptionOven(string firm, string doi, string series)
        {
            Notify?.Invoke($"Firm of Oven {firm}\nDate of issue of Oven {doi}\nRelease series of Oven {series}");
        }
    }

    class VacuumCleaner
    {
        public event Message Notify;
        public void DescriptionVC(string firm, string doi, string series)
        {
            Notify?.Invoke($"Firm of VacuumCleaner {firm}\nDate of issue of VacuumCleaner {doi}\nRelease series of VacuumCleaner {series}");
        }
    }

    public delegate void Message(string mes);
    class Program
    {
        static void Main(string[] args)
        {
            {
                Console.WriteLine("HARDWARE STORE");
                Console.WriteLine("1 - iron");
                Console.WriteLine("2 - fridge");
                Console.WriteLine("3 - microwave");
                Console.WriteLine("4 - oven");
                Console.WriteLine("5 - vacuum cleaner");
                Console.WriteLine("6 - exit");
                while (true)
                {
                    Console.WriteLine("Select an item from the list");
                    int z = Int32.Parse(Console.ReadLine());
                    if (z == 1)
                    {
                        Iron iron = new Iron();
                        iron.Notify += message;
                        iron.DescriptionIron("BOSCH", "18 december 2021", "dfgstrh45\n");
                        iron.DescriptionIron("DYSON", "14 december 2021", "sg35gea\n");
                        iron.DescriptionIron("BRAUN", "12 december 2021", "afdb35hb");
                        void message(string mes) => Console.WriteLine(mes);
                        Console.WriteLine();
                    }
                    else if (z == 2)
                    {
                        Fridge fridge = new Fridge();
                        fridge.Notify += message;
                        fridge.DescriptionFridge("BOSCH", "17 december 2021", "34gee5hfd\n");
                        fridge.DescriptionFridge("DYSON", "21 december 2021", "egh54hdf");
                        fridge.DescriptionFridge("BRAUN", "118 december 2021", "344yh56jh\n");
                        void message(string mes) => Console.WriteLine(mes);
                        Console.WriteLine();
                    }
                    else if (z == 3)
                    {
                        Microwave microwave = new Microwave();
                        microwave.Notify += message;
                        microwave.DescriptionMicrowave("BOSCH", "31 december 2021", "34gthbdfs\n");
                        microwave.DescriptionMicrowave("DYSON", "15 december 2021", "5hb4w6hdf\n");
                        microwave.DescriptionMicrowave("SAMSUNG", "17 december 2021", "eh5g54hdf");
                        void message(string mes) => Console.WriteLine(mes);
                        Console.WriteLine();
                    }
                    else if (z == 4)
                    {
                        Oven oven = new Oven();
                        oven.Notify += message;
                        oven.DescriptionOven("BOSCH", "1 december 2021", "34gh45h\n");
                        oven.DescriptionOven("DYSON", "15 december 2021", "34hgdfsb");
                        oven.DescriptionOven("BRAUN", "16 december 2021", "35h64hdf");
                        void message(string mes) => Console.WriteLine(mes);
                        Console.WriteLine();
                    }
                    else if (z == 5)
                    {
                        VacuumCleaner vacuumcleaner = new VacuumCleaner();
                        vacuumcleaner.Notify += message;
                        vacuumcleaner.DescriptionVC("BOSCH", "11 december 2021", "e5h45hfd\n");
                        vacuumcleaner.DescriptionVC("DYSON", "12 december 2021", "5h54hdf\n");
                        vacuumcleaner.DescriptionVC("BRAUN", "13 december 2021", "45h64hfds");
                        void message(string mes) => Console.WriteLine(mes);
                        Console.WriteLine();
                    }
                    else if (z == 6)
                    {
                        break;
                    }
                }
                Console.ReadLine();
            }
        }
    }
}

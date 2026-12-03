using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba17
{
    class Iron
    {
        public Message DescriptionIron = (string z1, string z2, string z3) => Console.WriteLine($"firm of Iron  {z1}\nDate of issue of Iron  {z2}\nrelease series of Iron  {z3}");
    }

    class Fridge
    {
        public Message DescriptionFridge = (string z1, string z2, string z3) => Console.WriteLine($"firm of Fridge  {z1}\nDate of issue of Fridge  {z2}\nrelease series of Fridge  {z3}");
    }

    class Microwave
    {
        public Message DescriptionMicrowave = (string z1, string z2, string z3) => Console.WriteLine($"firm of Microwave  {z1}\nDate of issue of Microwave  {z2}\nrelease series of Microwave  {z3}");
    }

    class Oven
    {
        public Message DescriptionOven = (string z1, string z2, string z3) => Console.WriteLine($"firm of Oven  {z1}\nDate of issue of Oven  {z2}\nrelease series of Oven  {z3}");
    }

    class VacuumCleaner
    {
        public Message DescriptionVC = (string z1, string z2, string z3) => Console.WriteLine($"firm of VacuumCleaner  {z1}\nDate of issue of VacuumCleaner  {z2}\nrelease series of VacuumCleaner  {z3}");
    }
    delegate void Message(string z1, string z2, string z3);
    class Program
    {
        static void Main(string[] args)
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
                Console.WriteLine("select an item from the list");
                int z = Int32.Parse(Console.ReadLine());
                if (z == 1)
                {
                    Message message1_1 = new Iron().DescriptionIron;
                    message1_1("BOSCH", "1 october 2020", "earg3t54");
                    Console.Write("\n");

                    Message message1_2 = new Iron().DescriptionIron;
                    message1_2("BRAUN", "2 october 2020", "5452356");
                    Console.Write("\n");

                    Message message1_3 = new Iron().DescriptionIron;
                    message1_3("VITEK", "3 october 2020", "w45gw45bdfs");
                    Console.Write("\n");
                }
                else if (z == 2)
                {
                    Message message2_1 = new Fridge().DescriptionFridge;
                    message2_1("BOSCH", "4 october 2020", "wervbw45");
                    Console.Write("\n");

                    Message message2_2 = new Fridge().DescriptionFridge;
                    message2_2("BRAUN", "14 october 2020", "45hg563hdf");
                    Console.Write("\n");

                    Message message2_3 = new Fridge().DescriptionFridge;
                    message2_3("ATLANT", "15 october 2020", "w45gb45bdf");
                    Console.Write("\n");
                }
                else if (z == 3)
                {
                    Message message3_1 = new Microwave().DescriptionMicrowave;
                    message3_1("BOSCH", "16 october 2020", "w4b545wb");
                    Console.Write("\n");

                    Message message3_2 = new Microwave().DescriptionMicrowave;
                    message3_2("BOSCH", "13 october 2020", "4w5b635b");
                    Console.Write("\n");

                    Message message3_3 = new Microwave().DescriptionMicrowave;
                    message3_3("BRAUN", "11 october 2020", "45bh563bn");
                    Console.Write("\n");
                }
                else if (z == 4)
                {
                    Message message4_1 = new Oven().DescriptionOven;
                    message4_1("BOSCH", "17 october 2020", "w45hbgdsv");
                    Console.Write("\n");

                    Message message4_2 = new Oven().DescriptionOven;
                    message4_2("BOSCH", "21 october 2020", "4w5b54b");
                    Console.Write("\n");

                    Message message4_3 = new Oven().DescriptionOven;
                    message4_3("BRAUN", "21 october 2020", "ewtb4e");
                    Console.Write("\n");
                }
                else if (z == 5)
                {
                    Message message5_1 = new VacuumCleaner().DescriptionVC;
                    message5_1("BOSCH", "18 october 2020", "45bh56b");
                    Console.Write("\n");

                    Message message5_2 = new VacuumCleaner().DescriptionVC;
                    message5_2("DYSON", "19 october 2020", "45bg45b");
                    Console.Write("\n");

                    Message message5_3 = new VacuumCleaner().DescriptionVC;
                    message5_3("BRAUN", "11 october 2020", "45bfds");
                    Console.Write("\n");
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

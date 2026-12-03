using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba16
{
    class Iron
    {
        public void FirmIron(string mes)
        {
            Console.WriteLine($"firm of iron {mes}");
        }
        public void DOIIron(string mes)
        {
            Console.WriteLine($"Date of issue of iron {mes}");
        }
        public void RSIron(string mes)
        {
            Console.WriteLine($"release series of iron {mes}");
        }
    }

    class Fridge
    {
        public void FirmFridge(string mes)
        {
            Console.WriteLine($"firm of fridge {mes}");
        }
        public void DOIFridge(string mes)
        {
            Console.WriteLine($"Date of issue of fridge {mes}");
        }
        public void RSIFridge(string mes)
        {
            Console.WriteLine($"release series of fridge {mes}");
        }
    }

    class Microwave
    {
        public void FirmMicrowave(string mes)
        {
            Console.WriteLine($"firm of microwave {mes}");
        }
        public void DOIMicrowave(string mes)
        {
            Console.WriteLine($"Date of issue of microwave {mes}");
        }
        public void RSIMicrowave(string mes)
        {
            Console.WriteLine($"release series of microwave {mes}");
        }
    }

    class Oven
    {
        public void FirmOven(string mes)
        {
            Console.WriteLine($"firm of oven {mes}");
        }
        public void DOIOven(string mes)
        {
            Console.WriteLine($"Date of issue of oven {mes}");
        }
        public void RSIOven(string mes)
        {
            Console.WriteLine($"release series of oven {mes}");
        }
    }

    class VacuumCleaner
    {
        public void FirmVC(string mes)
        {
            Console.WriteLine($"firm of vacuum cleaner {mes}");
        }
        public void DOIVC(string mes)
        {
            Console.WriteLine($"Date of issue of vacuum cleaner {mes}");
        }
        public void RSIVC(string mes)
        {
            Console.WriteLine($"release series of vacuum cleaner {mes}");
        }
    }
    public delegate void Message(string mes);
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
                    Message message1_1 = new Iron().FirmIron;
                    Message message1_2 = new Iron().DOIIron;
                    Message message1_3 = new Iron().RSIron;
                    message1_1.Invoke("BOSCH");
                    message1_2.Invoke("1 november 2022");
                    message1_3.Invoke("2q3tr34gsfdvgbf");
                    Console.Write("\n");

                    Message message1_4 = new Iron().FirmIron;
                    Message message1_5 = new Iron().DOIIron;
                    Message message1_6 = new Iron().RSIron;
                    message1_4.Invoke("BRAUN");
                    message1_5.Invoke("2 november 2022");
                    message1_6.Invoke("sfvrtgbtrtb");
                    Console.Write("\n");

                    Message message1_7 = new Iron().FirmIron;
                    Message message1_8 = new Iron().DOIIron;
                    Message message1_9 = new Iron().RSIron;
                    message1_7.Invoke("BOSCH");
                    message1_8.Invoke("3 november 2022");
                    message1_9.Invoke("ertgvbrtsb");
                    Console.Write("\n");
                }
                else if (z == 2)
                {
                    Message message2_1 = new Fridge().FirmFridge;
                    Message message2_2 = new Fridge().DOIFridge;
                    Message message2_3 = new Fridge().RSIFridge;
                    message2_1.Invoke("BOSCH");
                    message2_2.Invoke("4 november 2022");
                    message2_3.Invoke("324t54ggds");
                    Console.Write("\n");

                    Message message2_4 = new Fridge().FirmFridge;
                    Message message2_5 = new Fridge().DOIFridge;
                    Message message2_6 = new Fridge().RSIFridge;
                    message2_4.Invoke("BOSCH");
                    message2_5.Invoke("5 november 2022");
                    message2_6.Invoke("234gfrev");
                    Console.Write("\n");

                    Message message2_7 = new Fridge().FirmFridge;
                    Message message2_8 = new Fridge().DOIFridge;
                    Message message2_9 = new Fridge().RSIFridge;
                    message2_7.Invoke("CRAM");
                    message2_8.Invoke("6 november 2022");
                    message2_9.Invoke("234gbgdsf");
                    Console.Write("\n");

                }
                else if (z == 3)
                {
                    Message message3_1 = new Microwave().FirmMicrowave;
                    Message message3_2 = new Microwave().DOIMicrowave;
                    Message message3_3 = new Microwave().RSIMicrowave;
                    message3_1.Invoke("BOSCH");
                    message3_2.Invoke("7 november 2022");
                    message3_3.Invoke("erb635vdf");
                    Console.Write("\n");

                    Message message3_4 = new Microwave().FirmMicrowave;
                    Message message3_5 = new Microwave().DOIMicrowave;
                    Message message3_6 = new Microwave().RSIMicrowave;
                    message3_4.Invoke("VITEK");
                    message3_5.Invoke("8 november 2022");
                    message3_6.Invoke("werbyetb46");
                    Console.Write("\n");

                    Message message3_7 = new Microwave().FirmMicrowave;
                    Message message3_8 = new Microwave().DOIMicrowave;
                    Message message3_9 = new Microwave().RSIMicrowave;
                    message3_7.Invoke("BOSCH");
                    message3_8.Invoke("9 november 2022");
                    message3_9.Invoke("43g5terbsd");
                    Console.Write("\n");
                }
                else if (z == 4)
                {
                    Message message4_1 = new Oven().FirmOven;
                    Message message4_2 = new Oven().DOIOven;
                    Message message4_3 = new Oven().RSIOven;
                    message4_1.Invoke("BOSCH");
                    message4_2.Invoke("10 november 2022");
                    message4_3.Invoke("bg536bte5y3");
                    Console.Write("\n");

                    Message message4_4 = new Oven().FirmOven;
                    Message message4_5 = new Oven().DOIOven;
                    Message message4_6 = new Oven().RSIOven;
                    message4_4.Invoke("VITALIK");
                    message4_5.Invoke("11 november 2022");
                    message4_6.Invoke("34g535gew");
                    Console.Write("\n");

                    Message message4_7 = new Oven().FirmOven;
                    Message message4_8 = new Oven().DOIOven;
                    Message message4_9 = new Oven().RSIOven;
                    message4_7.Invoke("BOSCH");
                    message4_8.Invoke("12 november 2022");
                    message4_9.Invoke("w4g34g5");
                    Console.Write("\n");
                }
                else if (z == 5)
                {
                    Message message5_1 = new VacuumCleaner().FirmVC;
                    Message message5_2 = new VacuumCleaner().DOIVC;
                    Message message5_3 = new VacuumCleaner().RSIVC;
                    message5_1.Invoke("VITAL");
                    message5_2.Invoke("13 november 2022");
                    message5_3.Invoke("34g554ge");
                    Console.Write("\n");

                    Message message5_4 = new VacuumCleaner().FirmVC;
                    Message message5_5 = new VacuumCleaner().DOIVC;
                    Message message5_6 = new VacuumCleaner().RSIVC;
                    message5_4.Invoke("BOSCH");
                    message5_5.Invoke("14 november 2022");
                    message5_6.Invoke("34g535hb");
                    Console.Write("\n");

                    Message message5_7 = new VacuumCleaner().FirmVC;
                    Message message5_8 = new VacuumCleaner().DOIVC;
                    Message message5_9 = new VacuumCleaner().RSIVC;
                    message5_7.Invoke("BOSCH");
                    message5_8.Invoke("15 november 2022");
                    message5_9.Invoke("34g5rwbt");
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

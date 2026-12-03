//интерфейс Супермаркет
using System;

namespace laba13
{
    interface ISupermarket
    {
        void Print();
        void Set();
    }

    class Supermarket : ISupermarket
    {
        int AmountOfBread;
        int AmountOfAlcohol;
        int AmountOfDairyProducts;

        public void Print()
        {
            Console.WriteLine($"Amount of bread {AmountOfBread}\nAmount of Alcohol {AmountOfAlcohol}\nAmount of Dairy Products {AmountOfDairyProducts}");
        }
        public void Set()
        {
            Console.Write("Enter bread: ");
            AmountOfBread = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter alcohol: ");
            AmountOfAlcohol = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter dairy production: ");
            AmountOfDairyProducts = Convert.ToInt32(Console.ReadLine());
        }
        public Supermarket(int AOB, int AOA, int AODP)
        {
            AmountOfBread = AOB;
            AmountOfAlcohol = AOA;
            AmountOfDairyProducts = AODP;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Supermarket supermarket = new Supermarket(10,10,10);
            supermarket.Print();
            Console.WriteLine();
            supermarket.Set();
            Console.WriteLine();
            supermarket.Print();
        }
    }
}

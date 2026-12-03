using System;
using System.Collections.Generic;
using System.Linq;

public class Microwave
{
    public int CodMicrowave { get; set; }
    public string Name { get; set; }
}
public class Shop
{
    public int CodMicrowave { get; set; }
    public string NameofShop { get; set; }
    public int Nalichie { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        var MicrowaveList = new List<Microwave>();
        MicrowaveList.Add(new Microwave() { CodMicrowave = 1, Name = "Microwave Bosch" });
        MicrowaveList.Add(new Microwave() { CodMicrowave = 2, Name = "Microwave Samsung" });
        MicrowaveList.Add(new Microwave() { CodMicrowave = 3, Name = "Microwave Panasonic" });

        var ShopList = new List<Shop>();
        ShopList.Add(new Shop() { CodMicrowave = 1, NameofShop = "5 Element", Nalichie = 5 });
        ShopList.Add(new Shop() { CodMicrowave = 2, NameofShop = "Warmex", Nalichie = 3 });
        ShopList.Add(new Shop() { CodMicrowave = 3, NameofShop = "TechShop", Nalichie = 50 });

        var joined = (from Microwave in MicrowaveList
                      join Shop in ShopList
                      on Microwave.CodMicrowave equals Shop.CodMicrowave
                      orderby Microwave.CodMicrowave descending
                      select new { Microwave=Microwave, Shop }).ToList();

        foreach (var element in joined)
        {
            Console.Write(element.Microwave.CodMicrowave);
            Console.Write(" - ");
            Console.Write(element.Microwave.Name);
            Console.Write(" - ");
            Console.Write(element.Shop.NameofShop);
            Console.Write(" - ");
            Console.WriteLine(element.Shop.Nalichie);
        }
        Console.ReadLine();
    }
}

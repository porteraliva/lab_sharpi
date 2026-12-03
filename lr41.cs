using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Microwave
{
    public string Name { get; set; }
    public string Firm { get; set; }
}
class Shop
{
    public string Name { get; set; }
    public string Address { get; set; }
}
class Manufacturer
{
    public string Name { get; set; }
    public string Country { get; set; }
}
class Program
{
    static void Main(string[] args)
    {
        List<Microwave> microwaves = new List<Microwave>
            {
                new Microwave{ Name = "Microwave 1", Firm = "Bosch"},
                new Microwave{ Name = "Microwave 2", Firm = "Panasonic"},
                new Microwave{ Name = "Microwave 3", Firm = "Bosch"},
                new Microwave{ Name = "Microwave 4", Firm = "Panasonic"},
                new Microwave{ Name = "Microwave 5", Firm = "Bosch"},
                new Microwave{ Name = "Microwave 6", Firm = "Samsung"},
                new Microwave{ Name = "Microwave 7", Firm = "Samsung"},
                new Microwave{ Name = "Microwave 8", Firm = "Vitek"},
            };
        List<Manufacturer> manufacturers = new List<Manufacturer> {
                new Manufacturer{ Name="Bosch", Country ="German"},
                new Manufacturer{ Name="Samsung", Country ="China"},
                new Manufacturer{ Name="Panasonic", Country ="Japan"},
                new Manufacturer{ Name="Vitek", Country ="Russia"},
            };
        List<Shop> shops = new List<Shop>
            {
                new Shop{ Name = "German", Address ="Berlin"},
                new Shop{ Name = "China", Address ="Pekin"},
                new Shop{ Name = "Japan", Address ="Tokyo"},
                new Shop{ Name = "Russia", Address ="Moscow"}
            };
        Grouping(microwaves);
        Join(manufacturers, shops);

        Console.ReadKey();
    }

    private static void Grouping(List<Microwave> microwaves)
    {
        Console.WriteLine("MICROWAVES");
        var groupMicrowave2 = from microwave in microwaves
                              group microwave by microwave.Firm into g
                              select new { Name = g.Key, Count = g.Count() };

        groupMicrowave2 = microwaves.GroupBy(g => g.Firm)
            .Select(g => new { Name = g.Key, Count = g.Count() });

        foreach (var item in groupMicrowave2)
        {
            Console.WriteLine($"{item.Name}: {item.Count}");
        }

        var groupMicrowave3 = from phone in microwaves
                              group phone by phone.Firm
                           into g
                              select new
                              {
                                  Name = g.Key,
                                  Count = g.Count(),
                                  Phones = from i in g select i
                              };

        groupMicrowave3 = microwaves.GroupBy(g => g.Firm)
            .Select(v => new {
                Name = v.Key,
                Count = v.Count(),
                Phones = v.Select(p => p)
            });

        Console.WriteLine("\nFIRMS");
        foreach (var group in groupMicrowave3)
        {
            Console.WriteLine($"{group.Name}: {group.Count}");
            foreach (var item in group.Phones)
            {
                Console.WriteLine(item.Name);
            }
            Console.WriteLine();
        }
    
   }
    private static void Join(List<Manufacturer> manufacturers, List<Shop> shops)
    {
        Console.WriteLine("MANUFACTURERS");
        var result = from manufacturer in manufacturers
                     join team in shops on manufacturer.Country equals team.Name
                     select new { Name = manufacturer.Name, Country = manufacturer.Country, Address = team.Address };
        foreach (var manufacturerInfo in result)
        {
            Console.WriteLine($"{manufacturerInfo.Name}, {manufacturerInfo.Country}, {manufacturerInfo.Address}");
        }
    }
}

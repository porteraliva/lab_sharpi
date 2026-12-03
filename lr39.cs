using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Computer
{
    public string Name { get; set; }
    public int Memory { get; set; }
}
class Network
{
    public string Name { get; set; }
    public int Number { get; set; }
}
class Program
{
    static void Main(string[] args)
    {
        List<Computer> computers = new List<Computer>()
        {
        new Computer { Name = "Компьютер1", Memory = 1 },
        new Computer { Name = "Компьютер2", Memory = 2 }
        };
        List<Network> networks = new List<Network>(){
        new Network {Name="Сеть1", Number = 3 },
        new Network {Name="Сеть2", Number = 4},
        };
        var networkss = from computer in computers
                        from network in networks
                        select new { Computer = computer.Name, Network = network.Name };

        foreach (var p in networkss)
            Console.WriteLine($"{p.Computer} - {p.Network} ");

    }
}

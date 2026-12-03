//Разработать программу с использованием наследования от базового класса Pet и наследников Cat, Dog, Parrot.
//Используя виртуальное наследование и виртуальные функции,
//не зная с объектом какого класса вы работаете, выведите на экран сведения о животном.

using System;

namespace laba11
{
    abstract class Worker
    {
        private string Name;
        private int Work;
        public virtual void Print()
        {
            Console.WriteLine("Info about pet: ");
        }
        public Worker(string name, int work)
        {
            Name = name;
            Work = work;
        }
    }
    class Manager : Worker
    {
        private string Name;
        private int Age;
        public Manager(string name, int age) : base(name, age) 
        {
            Name = name;
            Age = age;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Name {Name}.\nAge {Age}.");
        }
    }
    class Developer : Worker
    {
        private string Name;
        private int Age;
        public Developer(string name, int age) : base(name, age)
        {
            Name = name;
            Age = age;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Name {Name}.\nAge {Age}.");
        }
    }
    class Coder : Worker
    {
        private string Name;
        private int Age;
        public Coder(string name, int age) : base(name, age)
        {
            Name = name;
            Age = age;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Name {Name}.\nAge {Age}.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Manager cat = new Manager("kot", 3);
            cat.Print();
            Developer dog = new Developer("sobaka", 5);
            dog.Print();
            Coder parrot = new Coder("papug", 1);
            parrot.Print();
        }
    }
}

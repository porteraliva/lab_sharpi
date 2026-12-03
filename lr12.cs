using System;

namespace ConsoleApp1
{
    abstract class Worker
    {
        private string FamilyName, Leader, Responsibility;
        private string[] Obj;

        public void Setobj()
        { 
            Console.Write("Enter number of employee ");
            int n = Convert.ToInt32(Console.ReadLine());
            this.Obj = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter Family Name ");
                Obj[i] = Console.ReadLine();
            }
        }
        public void Getobj()
        {
            for (int i = 0; i < Obj.Length; i++)
            {
                Console.WriteLine(Obj[i]);
            }
        }

        virtual public void Printobj()
        {
            Console.WriteLine("Employees ");
            for (int i = 0; i < Obj.Length; i++)
            {
                Console.WriteLine(Obj[i]);
            }
        }
        public void Setres()
        {
            Console.Write("Enter responsibility");
            Responsibility = Console.ReadLine();
        }

        virtual public void Printres()
        {
            Console.WriteLine(Responsibility);
        }
        public void SetFN()
        {
            Console.Write("Enter Family Name");
            FamilyName = Console.ReadLine();
        }
    }

    class Manager : Worker
    {
        private string FamilyName, Leader, Responsibility;
        private string[] Obj;

        public override void Printobj()
        {
            Console.WriteLine("Employees " + FamilyName);
            base.Printobj();
        }
        public override void Printres()
        {
            Console.WriteLine("Responsibilities" + FamilyName);
            base.Printres();
        }
    }

    class Developer : Worker
    {
        private string FamilyName, Leader, Responsibility;
        private string[] Subject;

        public override void Printobj()
        {
            Console.WriteLine("Employees" + FamilyName);
            base.Printobj();
        }
        public override void Printres()
        {
            Console.WriteLine("Responsibilities " + FamilyName);
            base.Printres();
        }
    }
    class Coder : Worker
    {
        private string LastName, Leader, O;
        private string[] Subject;

        public override void Printobj()
        {
            Console.WriteLine("Employees " + LastName);
            base.Printobj();
        }

        public override void Printres()
        {
            Console.WriteLine("Responsibilities  " + LastName);
            base.Printres();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager();
            manager.SetFN();
            manager.Setres();
            manager.Printres();
            manager.Setobj();
            manager.Getobj();

            Developer developer = new Developer();
            developer.SetFN();
            developer.Setres();
            developer.Printres();
            developer.Setobj();
            developer.Getobj();

            Coder coder = new Coder();
            coder.SetFN();
            coder.Setres();
            coder.Printres();
            coder.Setobj();
            coder.Getobj();
        }
    }
}
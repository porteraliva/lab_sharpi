using System;

namespace laba14
{
    interface IBuilding
    {
        void Name();
        void Square();
        void YearsOld();
    }
    interface IPublicBulding : IBuilding
    {
        void Attendance();
        void MaximumCapacity();
        void WorkingHours();
    }
    class Theater : IPublicBulding
    {
        private string name { get; set; }
        private string square { get; set; }
        private string yearsold { get; set; }
        private string attendance { get; set; }
        private string maximumcapacity { get; set; }
        private string workinghours { get; set; }

        public Theater(string name, string square, string yearsold, string attendance, string maximumcapacity, string workinghours)
        {
            this.name = name;
            this.square = square;
            this.yearsold = yearsold;
            this.attendance = attendance;
            this.maximumcapacity = maximumcapacity;
            this.workinghours = workinghours;
        }
        public void Name() => Console.WriteLine($"Name is {name}");
        public void Square() => Console.WriteLine($"Square is {square}");
        public void YearsOld() => Console.WriteLine($"Number of years of the building is {yearsold}");
        public void Attendance() => Console.WriteLine($"Attendance is {attendance} people per day");
        public void MaximumCapacity() => Console.WriteLine($"Maximum capacity is {maximumcapacity} people");
        public void WorkingHours() => Console.WriteLine($"Working hours {workinghours}");
    }

    class Program
    {
        static void Main(string[] args)
        {
            Theater theater = new Theater("Versailles", "1253 m", "20", "2000", "10000", "from 10 a.m. to 10 p.m.");
            theater.Name();
            theater.Square();
            theater.YearsOld();
            theater.Attendance();
            theater.MaximumCapacity();
            theater.WorkingHours();
            Console.ReadLine();

        }
    }
}

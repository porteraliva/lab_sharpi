using System;

namespace laba3._1
{
        class Household_appliances
        {
            static void Main(string[] args)
            {
                Washing_machine washing_machine1 = new Washing_machine();
                Console.Write("Enter firm - ");
                string n = Console.ReadLine();
                washing_machine1.setfirm(n);
                Console.Write("Enter year of issue - ");
                int x = Convert.ToInt32(Console.ReadLine());
                washing_machine1.setyear_of_issue(x);
                Console.Write("Enter model - ");
                string z = Console.ReadLine();
                washing_machine1.setmodel(z);
                Console.Write("\nFirm of the waching machine №1 is ");
                washing_machine1.getfirm();
                Console.Write("Year of issue of the waching machine №1 is ");
                washing_machine1.getyear_of_issue();
                Console.Write("Model of the waching machine №1 is ");
                washing_machine1.getmodel();

            Washing_machine washing_machine2 = new Washing_machine();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            washing_machine1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            washing_machine1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            washing_machine1.setmodel(z);
            Console.Write("\nFirm of the waching machine №2 is ");
            washing_machine1.getfirm();
            Console.Write("Year of issue of the waching machine №2 is ");
            washing_machine1.getyear_of_issue();
            Console.Write("Model of the waching machine №2 is ");
            washing_machine1.getmodel();

            Washing_machine washing_machine3 = new Washing_machine();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            washing_machine1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            washing_machine1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            washing_machine1.setmodel(z);
            Console.Write("\nFirm of the waching machine №3 is ");
            washing_machine1.getfirm();
            Console.Write("Year of issue of the waching machine №3 is ");
            washing_machine1.getyear_of_issue();
            Console.Write("Model of the waching machine №3 is ");
            washing_machine1.getmodel();

            Vacuum_cleaner vacuum_cleaner = new Vacuum_cleaner();
                Console.Write("\nEnter firm - ");
                n = Console.ReadLine();
                vacuum_cleaner.setfirm(n);
                Console.Write("Enter year of issue - ");
                x = Convert.ToInt32(Console.ReadLine());
                vacuum_cleaner.setyear_of_issue(x);
                Console.Write("Enter model - ");
                z = Console.ReadLine();
                vacuum_cleaner.setmodel(z);
                Console.Write("\nFirm of the vacuum cleaner is ");
                vacuum_cleaner.getfirm();
                Console.Write("Year of issue of the vacuum cleaner is ");
                vacuum_cleaner.getyear_of_issue();
                Console.Write("Model of the vacuum cleaner is ");
                vacuum_cleaner.getmodel();

                Fridge fridge = new Fridge();
                Console.Write("\nEnter firm - ");
                n = Console.ReadLine();
                fridge.setfirm(n);
                Console.Write("Enter year of issue - ");
                x = Convert.ToInt32(Console.ReadLine());
                fridge.setyear_of_issue(x);
                Console.Write("Enter model - ");
                z =Console.ReadLine();
                fridge.setmodel(z);
                Console.Write("\nFirm of the fridge is ");
                fridge.getfirm();
                Console.Write("Year of issue of the fridge is ");
                fridge.getyear_of_issue();
                Console.Write("Model of the fridge is ");
                fridge.getmodel();

                Iron iron = new Iron();
                Console.Write("\nEnter firm - ");
                n = Console.ReadLine();
                iron.setfirm(n);
                Console.Write("Enter year of issue - ");
                x = Convert.ToInt32(Console.ReadLine());
                iron.setyear_of_issue(x);
                Console.Write("Enter model - ");
                z = Console.ReadLine();
                iron.setmodel(z);
                Console.Write("\nFirm of the iron is ");
                iron.getfirm();
                Console.Write("Year of issue of the iron is ");
                iron.getyear_of_issue();
                Console.Write("Model of the iron is ");
                iron.getmodel();


                Microwave microwave = new Microwave();
                Console.Write("\nEnter firm - ");
                n = Console.ReadLine();
                microwave.setfirm(n);
                Console.Write("Enter year of issue - ");
                x = Convert.ToInt32(Console.ReadLine());
                microwave.setyear_of_issue(x);
                Console.Write("Enter model - ");
                z = Console.ReadLine();
                microwave.setmodel(z);
                Console.Write("\nFirm of the microwave is ");
                microwave.getfirm();
                Console.Write("Year of issue of the microwave is ");
                 microwave.getyear_of_issue();
                Console.Write("Model of the microwave is ");
                microwave.getmodel();
            }
                class Washing_machine
                {
                string firm;
                int year_of_issue;
                string model;
                public void getfirm()
                {
                    Console.WriteLine(firm);
                }
                public void setfirm(string n)
                {
                    this.firm = n;
                }
                public void getyear_of_issue()
                {
                    Console.WriteLine(year_of_issue);
                }
                public void setyear_of_issue(int x)
                {
                    this.year_of_issue = x;
                }
                public void getmodel()
                {
                    Console.WriteLine(model);
                }
                public void setmodel(string z)
                {
                    this.model = z;
                }

                }
                class Vacuum_cleaner
                {
                string firm;
                int year_of_issue;
                string model;
                public void getfirm()
                {
                    Console.WriteLine(firm);
                }
                public void setfirm(string n)
                {
                    this.firm = n;
                }
                public void getyear_of_issue()
                {
                    Console.WriteLine(year_of_issue);
                }
                public void setyear_of_issue(int x)
                {
                    this.year_of_issue = x;
                }
                public void getmodel()
                {
                    Console.WriteLine(model);
                }
                public void setmodel(string z)
                {
                    this.model = z;
                }

                }
                class Fridge
                {
                string firm;
                int year_of_issue;
                string model;
                public void getfirm()
                {
                    Console.WriteLine(firm);
                }
                public void setfirm(string n)
                {
                    this.firm = n;
                }
                public void getyear_of_issue()
                {
                    Console.WriteLine(year_of_issue);
                }
                public void setyear_of_issue(int x)
                {
                    this.year_of_issue = x;
                }
                public void getmodel()
                {
                    Console.WriteLine(model);
                }
                public void setmodel(string z)
                {
                    this.model = z;
                }

                }
        
                class Iron
        
                {
                string firm;
                int year_of_issue;
                string model;
                public void getfirm()
                {
                    Console.WriteLine(firm);
                }
                public void setfirm(string n)
                {
                    this.firm = n;
                }
                public void getyear_of_issue()
                {
                    Console.WriteLine(year_of_issue);
                }
                public void setyear_of_issue(int x)
                {
                    this.year_of_issue = x;
                }
                public void getmodel()
                {
                    Console.WriteLine(model);
                }
                public void setmodel(string z)
                {
                    this.model = z;
                }

                }
                class Microwave
                {
                string firm;
                int year_of_issue;
                string model;
                public void getfirm()
                {
                    Console.WriteLine(firm);
                }
                public void setfirm(string n)
                {
                    this.firm = n;
                }
                public void getyear_of_issue()
                {
                    Console.WriteLine(year_of_issue);
                }
                public void setyear_of_issue(int x)
                {
                    this.year_of_issue = x;
                }
                public void getmodel()
                {
                    Console.WriteLine(model);
                }
                public void setmodel(string z)
                {
                    this.model = z;
                }

                }
    }
}

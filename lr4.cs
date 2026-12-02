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
            washing_machine2.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            washing_machine2.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            washing_machine2.setmodel(z);
            Console.Write("\nFirm of the waching machine №2 is ");
            washing_machine2.getfirm();
            Console.Write("Year of issue of the waching machine №2 is ");
            washing_machine2.getyear_of_issue();
            Console.Write("Model of the waching machine №2 is ");
            washing_machine2.getmodel();

            Washing_machine washing_machine3 = new Washing_machine();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            washing_machine3.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            washing_machine3.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            washing_machine3.setmodel(z);
            Console.Write("\nFirm of the waching machine №3 is ");
            washing_machine3.getfirm();
            Console.Write("Year of issue of the waching machine №3 is ");
            washing_machine3.getyear_of_issue();
            Console.Write("Model of the waching machine №3 is ");
            washing_machine3.getmodel();

            Vacuum_cleaner vacuum_cleaner1 = new Vacuum_cleaner();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            vacuum_cleaner1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            vacuum_cleaner1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            vacuum_cleaner1.setmodel(z);
            Console.Write("\nFirm of the vacuum cleaner №1 is ");
            vacuum_cleaner1.getfirm();
            Console.Write("Year of issue of the vacuum cleaner №1 is ");
            vacuum_cleaner1.getyear_of_issue();
            Console.Write("Model of the vacuum cleaner №1 is ");
            vacuum_cleaner1.getmodel();

            Vacuum_cleaner vacuum_cleaner2 = new Vacuum_cleaner();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            vacuum_cleaner2.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            vacuum_cleaner2.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            vacuum_cleaner2.setmodel(z);
            Console.Write("\nFirm of the vacuum cleaner №2 is ");
            vacuum_cleaner2.getfirm();
            Console.Write("Year of issue of the vacuum cleaner №2 is ");
            vacuum_cleaner2.getyear_of_issue();
            Console.Write("Model of the vacuum cleaner №2 is ");
            vacuum_cleaner2.getmodel();

            Vacuum_cleaner vacuum_cleaner3 = new Vacuum_cleaner();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            vacuum_cleaner3.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            vacuum_cleaner3.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            vacuum_cleaner3.setmodel(z);
            Console.Write("\nFirm of the vacuum cleaner №3 is ");
            vacuum_cleaner3.getfirm();
            Console.Write("Year of issue of the vacuum cleaner №3 is ");
            vacuum_cleaner3.getyear_of_issue();
            Console.Write("Model of the vacuum cleaner №3 is ");
            vacuum_cleaner3.getmodel();

            Fridge fridge1 = new Fridge();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            fridge1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            fridge1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            fridge1.setmodel(z);
            Console.Write("\nFirm of the fridge №1 is ");
            fridge1.getfirm();
            Console.Write("Year of issue of the fridge №1 is ");
            fridge1.getyear_of_issue();
            Console.Write("Model of the fridge №1 is ");
            fridge1.getmodel();

            Fridge fridge2 = new Fridge();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            fridge2.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            fridge2.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            fridge2.setmodel(z);
            Console.Write("\nFirm of the fridge №2 is ");
            fridge2.getfirm();
            Console.Write("Year of issue of the fridge №2 is ");
            fridge2.getyear_of_issue();
            Console.Write("Model of the fridge №2 is ");
            fridge2.getmodel();

            Fridge fridge3 = new Fridge();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            fridge3.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            fridge3.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            fridge3.setmodel(z);
            Console.Write("\nFirm of the fridge №3 is ");
            fridge3.getfirm();
            Console.Write("Year of issue of the fridge №3 is ");
            fridge3.getyear_of_issue();
            Console.Write("Model of the fridge №3 is ");
            fridge3.getmodel();

            Iron iron1 = new Iron();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            iron1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            iron1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            iron1.setmodel(z);
            Console.Write("\nFirm of the iron №1 is ");
            iron1.getfirm();
            Console.Write("Year of issue of the iron №1 is ");
            iron1.getyear_of_issue();
            Console.Write("Model of the iron №1 is ");
            iron1.getmodel();

            Iron iron2 = new Iron();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            iron2.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            iron2.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            iron2.setmodel(z);
            Console.Write("\nFirm of the iron №2 is ");
            iron2.getfirm();
            Console.Write("Year of issue of the iron №2 is ");
            iron2.getyear_of_issue();
            Console.Write("Model of the iron №2 is ");
            iron2.getmodel();

            Iron iron3 = new Iron();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            iron3.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            iron3.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            iron3.setmodel(z);
            Console.Write("\nFirm of the iron №3 is ");
            iron3.getfirm();
            Console.Write("Year of issue of the iron №3 is ");
            iron3.getyear_of_issue();
            Console.Write("Model of the iron №3 is ");
            iron3.getmodel();

            Microwave microwave1 = new Microwave();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            microwave1.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            microwave1.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            microwave1.setmodel(z);
            Console.Write("\nFirm of the microwave №1 is ");
            microwave1.getfirm();
            Console.Write("Year of issue of the microwave №1 is ");
            microwave1.getyear_of_issue();
            Console.Write("Model of the microwave №1 is ");
            microwave1.getmodel();

            Microwave microwave2 = new Microwave();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            microwave2.setfirm(n);
            Console.Write("Enter year of issue - ");
            x = Convert.ToInt32(Console.ReadLine());
            microwave2.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            microwave2.setmodel(z);
            Console.Write("\nFirm of the microwave №2 is ");
            microwave2.getfirm();
            Console.Write("Year of issue of the microwave №2 is ");
            microwave2.getyear_of_issue();
            Console.Write("Model of the microwave №2 is ");
            microwave2.getmodel();

            Microwave microwave3 = new Microwave();
            Console.Write("\nEnter firm - ");
            n = Console.ReadLine();
            microwave3.setfirm(n);
            Console.Write("Enter year of issue  - ");
            x = Convert.ToInt32(Console.ReadLine());
            microwave3.setyear_of_issue(x);
            Console.Write("Enter model - ");
            z = Console.ReadLine();
            microwave3.setmodel(z);
            Console.Write("\nFirm of the microwave №3 is ");
            microwave3.getfirm(); 
            Console.Write("Year of issue of the microwave №3 is ");
            microwave3.getyear_of_issue();
            Console.Write("Model of the microwave №3 is ");
            microwave3.getmodel();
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

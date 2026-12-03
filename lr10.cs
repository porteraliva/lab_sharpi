//Описать структуру с именем STUDENT, содержащую следующие поля:
//-фамилия и инициалы; -номер группы; -успеваемость(массив из пяти элементов).
//Написать программу, выполняющую следующие действия:
//-ввод с клавиатуры данных; -вывод на экран фамилий и номеров групп для всех студентов,
//имеющих хотя бы одну оценку 2; если таких студентов нет, вывести соответствующее сообщение.
using System;

namespace laba10
{
    class Program
    {
        struct STUDENT
        {
            public string Surname_initials;
            public string Group;
            public string Progress;
            public string[] Marks;
            public void Print()
            {
                Console.WriteLine($"Surname and initials - {Surname_initials}\nGroup - {Group}");
            }

            public void Set() 
            {
                Console.Write("Enter Surname and initials ");
                Surname_initials = Console.ReadLine();
                Console.Write("Enter group ");
                Group = Console.ReadLine();
                Console.Write("Enter marks ");
                Progress = Console.ReadLine();
                Marks = Progress.Split(" ");
            }

        }
        static void Main(string[] args)
        {
            Console.Write("Enter number of students ");
            int n = Convert.ToInt32(Console.ReadLine());
            STUDENT[] student = new STUDENT[n];
            Console.Clear();
            for (int i = 0; i < n; i++)
            {
                student[i].Set();
                Console.Clear();
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < student[i].Marks.Length; j++)
                {
                    if (student[i].Marks[j] == "2")
                    {
                        student[i].Print();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("There are not students with mark 2");
                        break;
                    }
                }
            }
        }
    }
}

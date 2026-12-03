using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;


class Program
{
    static void Main(string[] args)
    {

        First();
        Console.WriteLine();

        Second();
        Console.WriteLine();

        Third();
        Console.WriteLine();

        Forth();
        Console.WriteLine();

        Fifth();
        Console.WriteLine();

        Sixth();
        Console.WriteLine();

        Seventh();
        Console.WriteLine();

        Eighth();
        Console.WriteLine();
        Console.ReadKey();
    }

    //умножение вектора размера 100000 на число
    static void First()
    {
        for (int i = 0; i < 5; i++)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Task task = new Task(() => MulByVector(10000));
            task.Start();
            Console.WriteLine($"ID: {task.Id}, status: {task.Status}");
            task.Wait();
            Console.WriteLine($"ID: {task.Id}, status: {task.Status}");
            sw.Stop();
            Console.WriteLine($"Productivity {sw.ElapsedMilliseconds}ms");
            Console.WriteLine();
        }
    }
    static void MulByVector(int k, object ob = null)
    {
        Random random = new Random();
        List<int> vector = new List<int>();
        for (int i = 0; i < k; i++)
        {
            vector.Add(random.Next(1, 10));
        }
        vector = vector.Select(x => x * 10).ToList();
    }

    //Реализуйте второй вариант этой же задачи с токеном отмены CancellationToken и отмените задачу.
    static void Second()
    {
        CancellationTokenSource cancellation = new CancellationTokenSource();

        Task task = Task.Run(() => MulByVector(1000, cancellation), cancellation.Token);
        try
        {
            cancellation.Cancel();
            task.Wait();
        }
        catch (Exception)
        {
            if (task.IsCanceled)
                Console.WriteLine("Task canceled");
        }
    }

    //Создайте три задачи с возвратом результата и используйте их для выполнения четвертой задачи. 
    static void Third()
    {
        Task<int> first = new Task<int>(() => new Random().Next(1, 9) * 100);
        Task<int> second = new Task<int>(() => new Random().Next(0, 9) * 10);
        Task<int> third = new Task<int>(() => new Random().Next(0, 9));

        first.Start();
        second.Start();
        third.Start();
        first.Wait();
        second.Wait();
        third.Wait();

        Task<int> number = new Task<int>(() => first.Result + second.Result + third.Result);
        number.Start();
        Console.WriteLine($"Number {number.Result}");
    }

    //Создайте задачу продолжения (continuation task) в двух вариантах:
    //1)C ContinueWith - планировка на основе завершения множества предшествующих задач
    //2) На основе объекта ожидания и методов GetAwaiter(),GetResult();

    static void Forth()
    {
        Task<int> task4 = new Task<int>(() => 100 + 10 + 1);
        Task show = task4.ContinueWith(sum => Console.WriteLine($"Sum {sum.Result}"));
        task4.Start();
        show.Wait();

        Task<double> sqrt = new Task<double>(() => Math.Sqrt(49));
        TaskAwaiter<double> awaiter = sqrt.GetAwaiter();
        awaiter.OnCompleted(() => Console.WriteLine($"Solution {sqrt.Result}"));
        sqrt.Start();
        sqrt.Wait();
        awaiter.GetResult();
        Thread.Sleep(10);
    }



    //Используя Класс Parallel распараллельте вычисления циклов For(), ForEach(). 
    static void Fifth()
    {
        int[] arr1 = new int[1000000];
        int[] arr2 = new int[1000000];
        Stopwatch stopwatch2 = new Stopwatch();
        stopwatch2.Start();
        Parallel.For(0, arr1.Length, t => arr1[t] = t);
        stopwatch2.Stop();
        Console.WriteLine($"Parallel.For: {stopwatch2.Elapsed}");

        Stopwatch stopwatch3 = new Stopwatch();
        stopwatch3.Start();
        for (int i = 0; i < arr2.Length; i++)
            arr2[i] = i + 1;

        stopwatch3.Stop();
        Console.WriteLine("foreach: " + stopwatch3.Elapsed);
        Stopwatch stopwatch4 = new Stopwatch();
        stopwatch4.Start();
        Parallel.ForEach<int>(new List<int>() { 1, 2, 3, 4 }, Factorial);
        stopwatch4.Stop();
        Console.WriteLine("Parallel.Foreach: " + stopwatch4.Elapsed);

        Stopwatch stopwatch5 = new Stopwatch();
        stopwatch5.Start();
        foreach (var m in new List<int>() { 1, 2, 3, 4 })
        {
            Factorial(m);
        }
        stopwatch5.Stop();
        Console.WriteLine("foreach: " + stopwatch5.Elapsed);
        Console.WriteLine();
    }

    static void Factorial(int num)
    {
        int result = 1;
        for (int i = 1; i <= num; i++)
            result *= i;

        Console.WriteLine($"Factorial of number {num} is {result}");
    }

    //Используя Parallel.Invoke() распараллельте выполнение блока операторов.
    static void Sixth()
    {
        int count = 0;
        int maxCount = 100;
        Parallel.Invoke(() =>
        {
            while (count < maxCount)
            {
                count++;
                Console.WriteLine($"Block1: {count}");

            }
        }, () =>
        {
            while (count < maxCount)
            {
                count++;
                Console.WriteLine($"Block2: {count}");
            }
        });
    }
    //Используя Класс BlockingCollection реализуйте следующую задачу:
    //Есть 5 поставщиков бытовой техники, они завозят уникальные товары на склад(каждый по одному) и
    //10 покупателей – покупают все подряд, если товара нет - уходят.В вашей задаче: cпрос превышает предложение.Изначально склад пустой.
    //У каждого поставщика своя скорость завоза товара.Каждый раз при изменении состоянии склада выводите наименования товаров на складе.


    static void Seventh()
    {
        BlockingCollection<string> bc = new BlockingCollection<string>(5);

        Task[] sellers = new Task[10]
        {
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Table"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Wardrabe"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Mirror"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Tumba"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Fridge"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Microwave"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Bed"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Door"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Vase"); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Add("Chair"); } })
        };

        Task[] consumers = new Task[5]
        {
                new Task(() => { while (true) { Thread.Sleep(3000); bc.Take(); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Take(); } }),
                new Task(() => { while (true) { Thread.Sleep(5000); bc.Take(); } }),
                new Task(() => { while (true) { Thread.Sleep(4000); bc.Take(); } }),
                new Task(() => { while (true) { Thread.Sleep(2500); bc.Take(); } })
        };

        foreach (var i in sellers)
            if (i.Status != TaskStatus.Running)
                i.Start();

        foreach (var i in consumers)
            if (i.Status != TaskStatus.Running)
                i.Start();

        int count = 1;
        while (true)
        {
            if (bc.Count != count && bc.Count != 0)
            {
                count = bc.Count;
                Thread.Sleep(500);
                Console.Clear();
                Console.WriteLine("STOCK");

                foreach (var i in bc)
                    Console.WriteLine(i);
            }
        }
    }

    //Используя async и await организуйте асинхронное выполнение метода.
    static void Eighth()
    {
        void Factorial()
        {
            int result = 1;
            for (int i = 1; i <= 6; i++)
            {
                result *= i;
            }
            Thread.Sleep(1000);
            Console.WriteLine($"factorial is {result}");
        }

        async void FactorialAsync()
        {
            Console.WriteLine("Start method FactorialAsync");
            await Task.Run(() => Factorial());
            Console.WriteLine("Finish method FactorialAsync");
        }
        FactorialAsync();
    }

}

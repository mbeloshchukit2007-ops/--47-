using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using ParallelFactorialRunner.Services;

namespace ParallelFactorialRunner
{
    internal static class Program
    {
        private const int ArraySize = 20;
        private const int MinRandom = 1;
        private const int MaxRandomInclusive = 12;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Створення масиву на 20 елементів і заповнення випадковими числами 1..12
            int[] values = new int[ArraySize];
            for (int idx = 0; idx < values.Length; idx++)
            {
                values[idx] = Random.Shared.Next(MinRandom, MaxRandomInclusive + 1);
            }

            Console.WriteLine($"Згенерований масив ({ArraySize} елементів):");
            Console.WriteLine(string.Join(", ", values));
            Console.WriteLine(new string('-', 45));

            // 2. Запуск окремого потоку Thread для кожного елемента масиву
            var calculator = new FactorialCalculator();
            var workers = new List<Thread>(ArraySize);

            foreach (int item in values)
            {
                var worker = new Thread(calculator.ExecuteForValue)
                {
                    Name = $"FactorialThread-{item}"
                };
                workers.Add(worker);
                worker.Start(item);
            }

            // 3. Очікування завершення усіх паралельних потоків
            foreach (Thread worker in workers)
            {
                worker.Join();
            }

            Console.WriteLine(new string('-', 45));
            Console.WriteLine("Розрахунок закінчено.");
        }
    }
}

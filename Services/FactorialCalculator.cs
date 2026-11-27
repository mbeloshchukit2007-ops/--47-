using System;

namespace ParallelFactorialRunner.Services
{
    /// <summary>
    /// Клас для паралельного обчислення факторіала в окремому потоці.
    /// </summary>
    public sealed class FactorialCalculator
    {
        private readonly object _consoleLock = new();

        /// <summary>
        /// Точка входу для потоку (ParameterizedThreadStart).
        /// Приймає ціле число, обчислює факторіал та виводить результат у консоль.
        /// </summary>
        public void ExecuteForValue(object? state)
        {
            if (state is not int num)
                return;

            long numF = CalculateFactorial(num);

            lock (_consoleLock)
            {
                Console.WriteLine($"факторіал числа: {num}! = {numF}");
            }
        }

        /// <summary>
        /// Обчислення факторіала числа n (для значень 1..12).
        /// </summary>
        private static long CalculateFactorial(int n)
        {
            if (n <= 1) return 1;

            long product = 1;
            int current = 2;
            while (current <= n)
            {
                product *= current;
                current++;
            }
            return product;
        }
    }
}

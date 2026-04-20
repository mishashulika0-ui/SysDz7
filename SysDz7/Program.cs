using System;
using System.IO;
using System.Threading;

namespace SysDz7
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("1 - Числа 0-50");
            Console.WriteLine("2 - Діапазон");
            Console.WriteLine("3 - Багато потоків");
            Console.WriteLine("4 - Max/Min/Avg");
            Console.WriteLine("5 - + файл");
            Console.Write("Виберіть: ");
            string choice = Console.ReadLine();

            if (choice == "1") Task1();
            else if (choice == "2") Task2();
            else if (choice == "3") Task3();
            else if (choice == "4") Task4();
            else if (choice == "5") Task5();
        }

        static void Task1()
        {
            Thread thread = new Thread(() =>
            {
                for (int i = 0; i <= 50; i++)
                {
                    Console.WriteLine(i);
                }
            });
            thread.Start();
            thread.Join();
        }

        static void Task2()
        {
            Console.Write("Початок: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Кінець: ");
            int end = int.Parse(Console.ReadLine());

            Thread thread = new Thread(() =>
            {
                for (int i = start; i <= end; i++)
                {
                    Console.WriteLine(i);
                }
            });
            thread.Start();
            thread.Join();
            Console.WriteLine("Готово");
        }

        static void Task3()
        {
            Console.Write("Початок: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Кінець: ");
            int end = int.Parse(Console.ReadLine());
            Console.Write("Кількість потоків: ");
            int threadCount = int.Parse(Console.ReadLine());

            int range = (end - start + 1) / threadCount;
            Thread[] threads = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int threadStart = start + i * range;
                int threadEnd = (i == threadCount - 1) ? end : threadStart + range - 1;

                threads[i] = new Thread(() =>
                {
                    for (int j = threadStart; j <= threadEnd; j++)
                    {
                        Console.WriteLine(j);
                    }
                });
                threads[i].Start();
            }

            foreach (Thread t in threads) t.Join();
            Console.WriteLine("Готово");
        }

        static void Task4()
        {
            int[] numbers = new int[10000];
            Random random = new Random();

            for (int i = 0; i < 10000; i++)
            {
                numbers[i] = random.Next(1, 1001);
            }

            int maxValue = 0;
            int minValue = 1001;
            long sumValue = 0;
            object locker = new object();

            Thread maxThread = new Thread(() =>
            {
                int localMax = 0;
                foreach (int num in numbers)
                {
                    if (num > localMax) localMax = num;
                }
                lock (locker) { maxValue = localMax; }
            });

            Thread minThread = new Thread(() =>
            {
                int localMin = 1001;
                foreach (int num in numbers)
                {
                    if (num < localMin) localMin = num;
                }
                lock (locker) { minValue = localMin; }
            });

            Thread avgThread = new Thread(() =>
            {
                long localSum = 0;
                foreach (int num in numbers)
                {
                    localSum += num;
                }
                lock (locker) { sumValue = localSum; }
            });

            maxThread.Start();
            minThread.Start();
            avgThread.Start();

            maxThread.Join();
            minThread.Join();
            avgThread.Join();

            double average = (double)sumValue / 10000;

            Console.WriteLine("Максимум: " + maxValue);
            Console.WriteLine("Мінімум: " + minValue);
            Console.WriteLine("Середнє: " + average.ToString("F2"));
        }

        static void Task5()
        {
            int[] numbers = new int[10000];
            Random random = new Random();

            for (int i = 0; i < 10000; i++)
            {
                numbers[i] = random.Next(1, 1001);
            }

            int maxValue = 0;
            int minValue = 1001;
            long sumValue = 0;
            object locker = new object();

            Thread maxThread = new Thread(() =>
            {
                int localMax = 0;
                foreach (int num in numbers)
                {
                    if (num > localMax) localMax = num;
                }
                lock (locker) { maxValue = localMax; }
            });

            Thread minThread = new Thread(() =>
            {
                int localMin = 1001;
                foreach (int num in numbers)
                {
                    if (num < localMin) localMin = num;
                }
                lock (locker) { minValue = localMin; }
            });

            Thread avgThread = new Thread(() =>
            {
                long localSum = 0;
                foreach (int num in numbers)
                {
                    localSum += num;
                }
                lock (locker) { sumValue = localSum; }
            });

            maxThread.Start();
            minThread.Start();
            avgThread.Start();

            maxThread.Join();
            minThread.Join();
            avgThread.Join();

            double average = (double)sumValue / 10000;

            Thread fileThread = new Thread(() =>
            {
                using (StreamWriter writer = new StreamWriter("results.txt"))
                {
                    writer.WriteLine("Числа:");
                    for (int i = 0; i < 10000; i++)
                    {
                        writer.Write(numbers[i] + " ");
                        if ((i + 1) % 20 == 0) writer.WriteLine();
                    }
                    writer.WriteLine();
                    writer.WriteLine("Максимум: " + maxValue);
                    writer.WriteLine("Мінімум: " + minValue);
                    writer.WriteLine("Середнє: " + average.ToString("F2"));
                }
            });

            fileThread.Start();
            fileThread.Join();

            Console.WriteLine("Максимум: " + maxValue);
            Console.WriteLine("Мінімум: " + minValue);
            Console.WriteLine("Середнє: " + average.ToString("F2"));
            Console.WriteLine("Збережено у results.txt");
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Tasks
{

class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Рівень 1 ===");

            Console.WriteLine("\n1. Виведення чисел від 1 до 10:");
            await Task.Run(async () =>
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(i);
                    await Task.Delay(200);
                }
            });

            Console.WriteLine("\n2. Сума чисел від 1 до 100:");
            Task<int> sumTask = Task.Run(() =>
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++)
                {
                    sum += i;
                }
                return sum;
            });

            int result = await sumTask;
            Console.WriteLine($"Результат: {result}");

            Console.WriteLine("\n=== Рівень 2 ===");

            Console.WriteLine("\n3. Три паралельні задачі:");
            Task task3a = Task.Run(() =>
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++) sum += i;
                Console.WriteLine($"Сума від 1 до 100: {sum}");
            });

            Task task3b = Task.Run(() =>
            {
                long factorial = 1;
                for (int i = 1; i <= 10; i++) factorial *= i;
                Console.WriteLine($"Факторіал 10: {factorial}");
            });

            Task task3c = Task.Run(() =>
            {
                Console.Write("Алфавіт: ");
                for (char c = 'A'; c <= 'Z'; c++) Console.Write(c + " ");
                Console.WriteLine();
            });

            await Task.WhenAll(task3a, task3b, task3c);

            Console.WriteLine("\n4. Таймер (5 секунд):");
            await StartTimer(5);

            Console.WriteLine("\n=== Рівень 3 ===");

            Console.WriteLine("\n5. Задача з продовженням:");
            await ProcessStringAsync();

            Console.WriteLine("\n6. Цепочка задач:");
            await ProcessNumbersChainAsync();

            Console.WriteLine("\n=== Рівень 4 ===");

            Console.WriteLine("\n7. Parallel.For - квадрати чисел:");
            Parallel.For(1, 21, i =>
            {
                Console.WriteLine($"Квадрат {i} = {i * i}");
            });

            Console.WriteLine("\n8. Parallel.ForEach - імена:");
            List<string> names = new List<string> { "Анна", "Богдан", "Вікторія", "Дмитро", "Олена" };
            Parallel.ForEach(names, name =>
            {
                Console.WriteLine($"{name} - {name.Length} букв");
            });

            Console.WriteLine("\n9. Parallel.Invoke - три методи:");
            int[] numbersArray = { 5, 12, 8, 3, 17, 9, 4, 21 };

            Parallel.Invoke(
                () => CalculateSum(numbersArray),
                () => FindMax(numbersArray),
                () => PrintArray(numbersArray)
            );
        }

        static async Task StartTimer(int seconds)
        {
            for (int i = 1; i <= seconds; i++)
            {
                await Task.Delay(2000);
                Console.WriteLine($"Таймер: {i} секунд");
            }
        }

        static async Task ProcessStringAsync()
        {
            Task<string> inputTask = Task.Run(() =>
            {
                Console.Write("Введіть рядок: ");
                return Console.ReadLine();
            });

            Task<int> countCharsTask = inputTask.ContinueWith(previousTask =>
            {
                string text = previousTask.Result;
                int count = text.Length;
                Console.WriteLine($"Кількість символів: {count}");
                return count;
            });

            Task saveToFileTask = countCharsTask.ContinueWith(async previousTask =>
            {
                string text = await inputTask;
                await File.WriteAllTextAsync("output.txt", text);
                Console.WriteLine("Рядок збережено у файл 'output.txt'");
            });

            await saveToFileTask;
        }

        static async Task ProcessNumbersChainAsync()
        {
            Task<List<int>> generateTask = Task.Run(() =>
            {
                List<int> numbers = new List<int>();
                Random rnd = new Random();
                for (int i = 0; i < 20; i++)
                {
                    numbers.Add(rnd.Next(1, 101));
                }
                Console.WriteLine($"Згенеровано {numbers.Count} чисел");
                return numbers;
            });

            Task<List<int>> filterTask = generateTask.ContinueWith(previousTask =>
            {
                List<int> evenNumbers = previousTask.Result.Where(n => n % 2 == 0).ToList();
                Console.WriteLine($"Знайдено {evenNumbers.Count} парних чисел");
                return evenNumbers;
            });

            Task<double> averageTask = filterTask.ContinueWith(previousTask =>
            {
                List<int> numbers = previousTask.Result;
                double average = numbers.Count > 0 ? numbers.Average() : 0;
                Console.WriteLine($"Середнє значення парних чисел: {average:F2}");
                return average;
            });

            await averageTask;
        }

        static void CalculateSum(int[] array)
        {
            int sum = array.Sum();
            Console.WriteLine($"Сума масиву: {sum}");
        }

        static void FindMax(int[] array)
        {
            int max = array.Max();
            Console.WriteLine($"Максимум масиву: {max}");
        }

        static void PrintArray(int[] array)
        {
            Console.Write("Елементи масиву: ");
            foreach (var num in array) Console.Write(num + " ");
            Console.WriteLine();
        }
    }
}

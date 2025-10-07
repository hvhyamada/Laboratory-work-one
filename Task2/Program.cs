using System;
using System.Text;

namespace Task2
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Завдання 2: Робота з масивом ===");

            int[] arr = GenerateRandomArray(10, 1, 100);

            Console.WriteLine("Отриманий масив:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + (i < arr.Length - 1 ? ", " : "\n"));
            }

            Console.WriteLine();

            Console.WriteLine("Сума елементів масиву: " + GetSum(arr));
            Console.WriteLine("Середнє значення: " + Math.Round(GetAverage(arr), 2));
            Console.WriteLine("Найменше число: " + GetMin(arr));
            Console.WriteLine("Найбільше число: " + GetMax(arr));

            Console.WriteLine("\nНатисніть клавішу для завершення...");
            Console.ReadKey();
        }

        public static int[] GenerateRandomArray(int n, int from, int to)
        {
            Random r = new Random();
            int[] temp = new int[n];
            for (int i = 0; i < n; i++)
            {
                temp[i] = r.Next(from, to + 1);
            }
            return temp;
        }

        public static int GetSum(int[] numbers)
        {
            int s = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                s += numbers[i];
            }
            return s;
        }

        public static double GetAverage(int[] numbers)
        {
            if (numbers.Length == 0) return 0;
            return (double)GetSum(numbers) / numbers.Length;
        }

        public static int GetMin(int[] numbers)
        {
            if (numbers.Length == 0) return 0;
            int min = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];
            }
            return min;
        }

        public static int GetMax(int[] numbers)
        {
            if (numbers.Length == 0) return 0;
            int max = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                    max = numbers[i];
            }
            return max;
        }
    }
}

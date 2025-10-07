using System;
using System.Text;

namespace Task1
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Завдання 1: Перевірка парності числа ===");
            Console.Write("Введіть будь-яке ціле число: ");

            string? userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out int value))
            {
                Console.WriteLine("Помилка! Введіть коректне ціле число.");
            }
            else
            {
                Console.WriteLine(GetMessage(value));
            }

            Console.WriteLine("\nДля завершення натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        public static string GetMessage(int number)
        {
            return IsEven(number) ? "Двері відкриваються!" : "Двері зачинені...";
        }
    }
}

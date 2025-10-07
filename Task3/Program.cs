using System;
using System.Text;

namespace Task3
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Завдання 3: Визначення вікової категорії ===");
            Console.Write("Введіть свій вік: ");

            string? userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out int years))
            {
                Console.WriteLine("Помилка! Введіть правильне число років.");
            }
            else
            {
                Console.WriteLine("Результат: " + ClassifyAge(years));
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
        public static string ClassifyAge(int age) 
        { 
            if (age < 0 || age > 120) return "Нереальний вік"; 
            else if (age < 12) return "Ви дитина"; 
            else if (age <= 17) return "Підліток"; 
            else if (age <= 59) return "Дорослий"; 
            else return "Пенсіонер"; 
        }
    }
}

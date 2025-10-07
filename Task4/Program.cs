using System;
using System.Text;

namespace Task4
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Завдання 4: Перевірка трикутника ===");

            Console.Write("Введіть сторону a: ");
            string? sa = Console.ReadLine();
            Console.Write("Введіть сторону b: ");
            string? sb = Console.ReadLine();
            Console.Write("Введіть сторону c: ");
            string? sc = Console.ReadLine();

            if (double.TryParse(sa, out double a) && double.TryParse(sb, out double b) && double.TryParse(sc, out double c))
            {
                if (a <= 0 || b <= 0 || c <= 0)
                {
                    Console.WriteLine("Сторони повинні бути більші за нуль!");
                }
                else if (!IsValidTriangle(a, b, c))
                {
                    Console.WriteLine("Такого трикутника не існує (порушена нерівність трикутника).");
                }
                else
                {
                    double p = GetPerimeter(a, b, c);
                    double s = GetArea(a, b, c);
                    string kind = GetTriangleType(a, b, c);

                    Console.WriteLine("\nРезультати обчислення:");
                    Console.WriteLine($"Периметр: {p:F2}");
                    Console.WriteLine($"Площа: {s:F2}");
                    Console.WriteLine($"Тип трикутника: {kind}");
                }
            }
            else
            {
                Console.WriteLine("Помилка! Потрібно вводити лише числа.");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб вийти...");
            Console.ReadKey();
        }

        public static bool IsValidTriangle(double a, double b, double c)
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        public static double GetPerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        public static double GetArea(double a, double b, double c)
        {
            double p = GetPerimeter(a, b, c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public static string GetTriangleType(double a, double b, double c)
        {
            const double eps = 0.001;
            double a2 = a * a, b2 = b * b, c2 = c * c;

            if (Math.Abs(a - b) < eps && Math.Abs(b - c) < eps)
                return "Рівносторонній";

            if (Math.Abs(a - b) < eps || Math.Abs(a - c) < eps || Math.Abs(b - c) < eps)
                return "Рівнобедрений";

            if (Math.Abs(a2 + b2 - c2) < eps || Math.Abs(a2 + c2 - b2) < eps || Math.Abs(b2 + c2 - a2) < eps)
                return "Прямокутний";

            return "Довільний";
        }
    }
}

using System;
using System.Text;

namespace Task5
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Завдання 5: Оцінки студентів у групах ===\n");

            // Задаємо оцінки для кожної групи
            int[][] marks = new int[][]
            {
                new int[] {85, 90, 78, 92, 88, 76, 95, 83, 79, 91, 87, 82, 89, 84, 80, 75, 93, 77, 86, 81},
                new int[] {65, 72, 68, 75, 70, 62, 78, 71, 67, 74, 69, 73, 66, 77, 64, 79, 63, 76, 61, 80, 60, 81, 59, 82, 58},
                new int[] {92, 95, 88, 96, 90, 94, 89, 93, 91, 97, 87, 98, 86, 99, 85, 100, 84, 83, 82, 81, 80},
                new int[] {55, 60, 65, 70, 58, 63, 68, 72, 57, 62, 67, 74, 59, 64, 69, 53, 61, 66, 71, 56, 54, 52}
            };

            PrintGroupStatistics(marks);

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб завершити...");
            Console.ReadKey();
        }

        public static double GetAverage(int[] marks)
        {
            if (marks.Length == 0) return 0;
            int total = 0;
            for (int i = 0; i < marks.Length; i++)
                total += marks[i];
            return (double)total / marks.Length;
        }

        public static int GetMin(int[] marks)
        {
            int min = marks[0];
            for (int i = 1; i < marks.Length; i++)
                if (marks[i] < min) min = marks[i];
            return min;
        }

        public static int GetMax(int[] marks)
        {
            int max = marks[0];
            for (int i = 1; i < marks.Length; i++)
                if (marks[i] > max) max = marks[i];
            return max;
        }

        public static void PrintGroupStatistics(int[][] groups)
        {
            Console.WriteLine($"Кількість груп: {groups.Length}\n");
            for (int i = 0; i < groups.Length; i++)
            {
                int[] g = groups[i];
                Console.WriteLine($"Група №{i + 1}:");
                Console.WriteLine($"  Студентів: {g.Length}");
                Console.WriteLine($"  Середній бал: {GetAverage(g):F2}");
                Console.WriteLine($"  Мінімальний бал: {GetMin(g)}");
                Console.WriteLine($"  Максимальний бал: {GetMax(g)}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}

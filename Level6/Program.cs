using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int[] temperatures = new int[10];

            for (int i = 0; i < temperatures.Length; i++)
            {
                temperatures[i] = random.Next(-10, 31);
            }

            Console.WriteLine("Температуры за 10 дней:");
            for (int i = 0; i < temperatures.Length; i++)
            {
                Console.WriteLine($"День {i + 1}: {temperatures[i]}°C");
            }
            Console.WriteLine();

            int maxTemp = temperatures.Max();
            int minTemp = temperatures.Min();

            Console.WriteLine($"Самая высокая температура: {maxTemp}°C");
            Console.WriteLine($"Самая низкая температура: {minTemp}°C");
            Console.WriteLine();

            double average = temperatures.Average();
            Console.WriteLine($"Средняя температура: {average:F1}°C");

            Console.WriteLine("Дни с температурой выше средней:");
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] > average)
                {
                    Console.WriteLine($"День {i + 1}: {temperatures[i]}°C");
                }
            }
            Console.WriteLine();

            Console.WriteLine("Мороз (< 0°C):");
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] < 0)
                {
                    Console.WriteLine($"  День {i + 1}: {temperatures[i]}°C");
                }
            }

            Console.WriteLine("Холодно (0-15°C):");
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] >= 0 && temperatures[i] <= 15)
                {
                    Console.WriteLine($"  День {i + 1}: {temperatures[i]}°C");
                }
            }

            Console.WriteLine("Тепло (> 15°C):");
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] > 15)
                {
                    Console.WriteLine($"  День {i + 1}: {temperatures[i]}°C");
                }
            }
        }
    }
}

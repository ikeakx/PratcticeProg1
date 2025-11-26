using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PratcticeProg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            int sum = 0;
            double avr = 0;
            int counter = 0;
            Random random = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 101);
            }
            Console.WriteLine("Массив чисел:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            Console.WriteLine();
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine($"Сумма всех чисел равна {sum}");
            avr = (double) sum / numbers.Length;
            Console.WriteLine($"Среднее арифмитическое массива: {avr}");
            for (int i = 0; i < numbers.Length;  i++)
            {
                if (numbers[i]%2 == 0)
                {
                    counter++;
                }
            }
            Console.WriteLine($"Количество четных чисел: {counter}");
        }
    }
}

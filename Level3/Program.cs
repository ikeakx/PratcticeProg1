using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] numbers = new double[15];
            Random random = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.NextDouble();
            }
            Console.WriteLine("Наш массив чисел: ");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            Console.WriteLine();
            // 1 макс и мин числа
            double maxNumber = numbers[0];
            double minNumber = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > maxNumber)
                {
                    maxNumber = numbers[i];
                }
                if (numbers[i] < minNumber)
                {
                    minNumber = numbers[i];
                }
            }
            Console.WriteLine($"Максимальное число массива: {maxNumber}, минимальное: {minNumber}");
            // разность 
            double diff = maxNumber - minNumber;
            Console.WriteLine($"Разность между максимальным и минимальным числом: {diff}");
            // эл-ы > ср. арифм
            double avr = 0;
            double sum = 0;
            int avrCounter = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine($"Сумма всех чисел равна {sum}, среднее арифметическое - {sum/numbers.Length}");
            avr = sum / numbers.Length;
            for (int i = 0;i < numbers.Length; i++)
            {
                if (numbers[i] > avr)
                {
                    avrCounter++; 
                }
            }
            Console.WriteLine($"Количество чисел больше среднего арифмитического: {avrCounter}");




        }
    }
}

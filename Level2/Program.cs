using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Level2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] str = new string[] { "Казань", "Москва", "Санкт-Петербург", "Иннополис", "Сочи", "Екатеринбург", "Владивосток" };
            string longest = str[0];
            Console.WriteLine("Массив строк:");
            for (int i = 0; i < str.Length; i++)
            {
                Console.WriteLine(str[i]);
            }
            Console.WriteLine();
            for (int i = 1; i < str.Length; i++)
            {
                if (str[i].Length > longest.Length)
                {
                    longest = str[i];
                    break;
                }
            }
            Console.WriteLine($"Самая длинная строка массива: {longest}");
            Console.WriteLine();
            Console.Write("Введите подстроку для поиска: ");
            string search = Console.ReadLine();
            Console.WriteLine($"Строки, содержащие '{search}':");
            bool found = false;
            for (int i = 0; i < str.Length; i++)
            {
                string current = str[i];
                bool contains = false;
                for (int j = 0; j <= current.Length - search.Length; j++)
                {
                    bool match = true;
                    for (int k = 0; k < search.Length; k++)
                    {
                        if (current[j + k] != search[k])
                        {
                            match = false;
                            break;
                        }
                    }
                    if (match)
                    {
                        contains = true;
                        break;
                    }
                }
                if (contains)
                {
                    Console.WriteLine($"{i}. {str[i]}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Не найдено строк с такой подстрокой");
            }
            Console.WriteLine();
            Console.Write("Введите строку для поиска первого вхождения: ");
            string searchString = Console.ReadLine();

            int firstIndex = -1;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == searchString)
                {
                    firstIndex = i;
                    break;
                }
            }

            if (firstIndex != -1)
            {
                Console.WriteLine($"Первое вхождение строки '{searchString}' найдено по индексу: {firstIndex}");
            }
            else
            {
                Console.WriteLine($"Строка '{searchString}' не найдена в массиве");
            }
        }
    }
}

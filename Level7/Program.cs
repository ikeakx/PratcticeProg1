using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] products = {
            "Хлеб-50-Еда",
            "Молоко-80-Еда",
            "Телефон-25000-Электроника",
            "Ноутбук-50000-Электроника",
            "Футболка-1200-Одежда",
            "Джинсы-3000-Одежда",
            "Яблоки-150-Еда",
            "Наушники-3500-Электроника",
            "Куртка-5000-Одежда",
            "Сыр-400-Еда",
            "Брюки-3000-Одежда"
            };
            Console.WriteLine("Все товары:");
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine(products[i]);
            }
            Console.WriteLine();

            Console.Write("Введите категорию: ");
            string category = Console.ReadLine();

            Console.WriteLine($"Товары в категории '{category}':");
            for (int i = 0; i < products.Length; i++)
            {
                if (products[i].Contains("-" + category))
                {
                    Console.WriteLine(products[i]);
                }
            }
            Console.WriteLine();

            Console.Write("Введите минимальную цену: ");
            int minPrice = int.Parse(Console.ReadLine());
            Console.Write("Введите максимальную цену: ");
            int maxPrice = int.Parse(Console.ReadLine());

            Console.WriteLine($"Товары от {minPrice} до {maxPrice} руб.:");
            for (int i = 0; i < products.Length; i++)
            {
                string[] parts = products[i].Split('-').ToArray();
                int price = int.Parse(parts[1]);

                if (price >= minPrice && price <= maxPrice)
                {
                    Console.WriteLine(products[i]);
                }
            }
            Console.WriteLine();

            Console.WriteLine("Товары по возрастанию цены:");

            for (int i = 0; i < products.Length - 1; i++)
            {
                for (int j = i + 1; j < products.Length; j++)
                {
                    string[] parts1 = products[i].Split('-');
                    string[] parts2 = products[j].Split('-');
                    int price1 = int.Parse(parts1[1]);
                    int price2 = int.Parse(parts2[1]);

                    if (price1 > price2)
                    {
                        string temp = products[i];
                        products[i] = products[j];
                        products[j] = temp;
                    }
                }
            }

            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine(products[i]);
            }
        }
    }
}

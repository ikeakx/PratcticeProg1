using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] staff = {
            "Иванов Иван Иванович - Разработчик",
            "Петров Петр Петрович - Менеджер",
            "Сидоров Сидор Сергеевич - Разработчик",
            "Андреева Екатерина Владимировна - Дизайнер",
            "Абрамов Кирилл Васильевич - Менеджер",
            "Смирнов Александр Александрович - Разработчик",
            "Козлова Анна Дмитриевна - Дизайнер",
            "Фет Афанасий Афанасьевич - Разработчик",
            "Пушкин Александр Сергеевич - Менеджер"
            };
            Console.WriteLine("Все сотрудники:");
            for (int i = 0 ; i < staff.Length; i++)
            {
                Console.WriteLine(staff[i]);
            }
            Console.WriteLine();

            // 1
            Console.Write("Введите должность для поиска: ");
            string searchPosition = Console.ReadLine();
            Console.WriteLine($"Сотрудники с должностью '{searchPosition}':");
            bool foundPosition = false;
            for (int i = 0; i < staff.Length; i++)
            {
                if (staff[i].Contains(" - " + searchPosition))
                {
                    Console.WriteLine($"{i}. {staff[i]}");
                    foundPosition = true;
                }
            }
            if (!foundPosition)
            {
                Console.WriteLine("Не найдено сотрудников с такой должностью");
            }

            // 2
            Console.Write("Введите первую букву фамилии: ");
            char searchLetter = Console.ReadLine()[0];

            Console.WriteLine($"Сотрудники с фамилией на букву '{searchLetter}':");
            bool foundLetter = false;
            for (int i = 0; i < staff.Length; i++)
            {
                if (staff[i][0] == searchLetter)
                {
                    Console.WriteLine($"{i}. {staff[i]}");
                    foundLetter = true;
                }
            }
            if (!foundLetter)
            {
                Console.WriteLine("Не найдено сотрудников с такой фамилией");
            }
            Console.WriteLine();

            // 3
            string[] sortedStaff = staff.OrderBy(s => s).ToArray();
            Console.WriteLine("Все сотрудники отсортированные по алфавиту:");
            for (int i = 0; i <= sortedStaff.Length; i++)
            {
                Console.WriteLine(sortedStaff[i]);
            }
        }
    }
}

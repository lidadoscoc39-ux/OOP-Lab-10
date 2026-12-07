using System;
using System.Collections.Generic;
using System.Globalization;
using SimpleClassLibrary;

namespace Lab10_Task2
{
    class Program
    {
        static Dictionary<string, Entrant> entrants = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int choice;
            do
            {
                Console.WriteLine("\n--- Завдання 2: Dictionary<string, Entrant> ---");
                Console.WriteLine("1. Створити словник абітурієнтів");
                Console.WriteLine("2. Додати або вилучити абітурієнта");
                Console.WriteLine("3. Пошук абітурієнта");
                Console.WriteLine("4. Вивести кількість елементів та всіх абітурієнтів");
                Console.WriteLine("5. Очистити словник");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт меню: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Некоректне введення. Введіть число.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateDictionary();
                        break;
                    case 2:
                        AddOrRemove();
                        break;
                    case 3:
                        SearchEntrant();
                        break;
                    case 4:
                        ShowCountAndAll();
                        break;
                    case 5:
                        ClearDictionary();
                        break;
                    case 0:
                        Console.WriteLine("Вихід із програми.");
                        break;
                    default:
                        Console.WriteLine("Невірний пункт меню.");
                        break;
                }
            } while (choice != 0);
        }

        static void CreateDictionary()
        {
            entrants = new Dictionary<string, Entrant>();

            Entrant first = new Entrant(
                "Іваненко А.П.",
                "101",
                4.92,
                true,
                new ZNO[] { new ZNO("Математика", 190.0), new ZNO("Англійська мова", 185.0) },
                4000.0
            );

            Entrant second = new Entrant(
                "Петренко М.С.",
                "102",
                4.55,
                false,
                new ZNO[] { new ZNO("Математика", 172.0), new ZNO("Фізика", 168.0) },
                4000.0
            );

            entrants[first.IdNum] = first;
            entrants[second.IdNum] = second;

            Console.WriteLine($"Словник створено. Кількість записів: {entrants.Count}");
        }

        static bool IsReady()
        {
            if (entrants == null)
            {
                Console.WriteLine("Спочатку створіть словник (пункт 1).");
                return false;
            }
            return true;
        }

        static void AddOrRemove()
        {
            if (!IsReady()) return;

            Console.WriteLine("1. Додати абітурієнта   2. Вилучити абітурієнта за ID");
            Console.Write("Оберіть дію: ");

            if (!int.TryParse(Console.ReadLine(), out int op)) return;

            if (op == 1)
            {
                Console.Write("Введіть ідентифікаційний код (ключ): ");
                string id = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("Ідентифікаційний код не може бути порожнім.");
                    return;
                }

                if (entrants.ContainsKey(id))
                {
                    Console.WriteLine("Абітурієнт із таким кодом уже існує у словнику.");
                    return;
                }

                Console.Write("Введіть прізвище та ініціали: ");
                string name = Console.ReadLine() ?? "Невідомо";

                Console.Write("Введіть середній бал атестата: ");
                double avg;
                while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out avg))
                {
                    Console.Write("Помилка. Введіть коректне число: ");
                }

                Console.Write("Нагороджений медаллю? (1 - так, 0 - ні): ");
                bool medal = (Console.ReadLine() ?? "").Trim() == "1";

                Console.Write("Введіть назву предмета ЗНО: ");
                string subj = Console.ReadLine() ?? "Математика";

                Console.Write("Введіть бал ЗНО: ");
                double score;
                while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out score))
                {
                    Console.Write("Помилка. Введіть коректне число: ");
                }

                Entrant e = new Entrant(name, id, avg, medal, new ZNO[] { new ZNO(subj, score) }, 4000.0);
                entrants.Add(id, e);
                Console.WriteLine("Абітурієнта додано до словника.");
            }
            else if (op == 2)
            {
                Console.Write("Введіть ідентифікаційний код для вилучення: ");
                string id = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine(entrants.Remove(id) ? "Абітурієнта вилучено." : "Абітурієнта з таким кодом не знайдено.");
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        static void SearchEntrant()
        {
            if (!IsReady()) return;

            Console.WriteLine("1. Пошук за ID (ключем)   2. Пошук за ПІБ");
            Console.Write("Оберіть спосіб пошуку: ");

            if (!int.TryParse(Console.ReadLine(), out int op)) return;

            if (op == 1)
            {
                Console.Write("Введіть ідентифікаційний код: ");
                string id = (Console.ReadLine() ?? "").Trim();
                if (entrants.TryGetValue(id, out Entrant found))
                {
                    Console.WriteLine("\nЗнайдено:");
                    Console.WriteLine(found.ToString());
                }
                else
                {
                    Console.WriteLine("Абітурієнта не знайдено.");
                }
            }
            else if (op == 2)
            {
                Console.Write("Введіть прізвище або його частину: ");
                string q = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                bool foundAny = false;

                foreach (var item in entrants)
                {
                    if (item.Value.FullName.ToLowerInvariant().Contains(q))
                    {
                        Console.WriteLine($"\nКлюч (ID): {item.Key}");
                        Console.WriteLine(item.Value.ToString());
                        foundAny = true;
                    }
                }

                if (!foundAny) Console.WriteLine("Збігів не знайдено.");
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        static void ShowCountAndAll()
        {
            if (!IsReady()) return;

            Console.WriteLine($"\nКількість абітурієнтів у словнику (Count): {entrants.Count}");
            foreach (var item in entrants)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Ключ (ID): {item.Key}");
                Console.WriteLine(item.Value.ToString());
            }
        }

        static void ClearDictionary()
        {
            if (!IsReady()) return;

            entrants.Clear();
            Console.WriteLine($"Словник очищено. Поточна кількість елементів: {entrants.Count}");
        }
    }
}
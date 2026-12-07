using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab10_Task1
{
    class Program
    {
        static List<string> strings = null;
        static List<double> doubles = null;
        static List<int> ints = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int choice;
            do
            {
                Console.WriteLine("\n--- Завдання 1: List<T> (string, double, int) ---");
                Console.WriteLine("1. Створити колекції");
                Console.WriteLine("2. Додати або вилучити елементи");
                Console.WriteLine("3. Пошук елементів");
                Console.WriteLine("4. Вивести кількість елементів та вміст списків");
                Console.WriteLine("5. Очистити колекції");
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
                        CreateCollections();
                        break;
                    case 2:
                        AddOrRemove();
                        break;
                    case 3:
                        SearchElement();
                        break;
                    case 4:
                        ShowCountAndItems();
                        break;
                    case 5:
                        ClearCollections();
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

        static void CreateCollections()
        {
            strings = new List<string> { "Тернопіль", "Львів", "Київ" };
            doubles = new List<double> { 12.5, 45.8, 99.1 };
            ints = new List<int> { 3, 7, 15, 22 };

            Console.WriteLine("Колекції створено.");
            ShowCountAndItems();
        }

        static bool IsReady()
        {
            if (strings == null || doubles == null || ints == null)
            {
                Console.WriteLine("Спочатку створіть колекції (пункт 1).");
                return false;
            }
            return true;
        }

        static void AddOrRemove()
        {
            if (!IsReady()) return;

            Console.WriteLine("1. Додати рядок (string)    2. Вилучити рядок (string)");
            Console.WriteLine("3. Додати дробове (double)  4. Вилучити дробове (double)");
            Console.WriteLine("5. Додати ціле (int)        6. Вилучити ціле (int)");
            Console.Write("Оберіть дію: ");

            if (!int.TryParse(Console.ReadLine(), out int op)) return;

            switch (op)
            {
                case 1:
                    Console.Write("Введіть рядок для додавання: ");
                    strings.Add(Console.ReadLine() ?? "");
                    Console.WriteLine("Елемент додано.");
                    break;
                case 2:
                    Console.Write("Введіть рядок для вилучення: ");
                    Console.WriteLine(strings.Remove(Console.ReadLine() ?? "") ? "Елемент вилучено." : "Елемент не знайдено.");
                    break;
                case 3:
                    Console.Write("Введіть число double для додавання: ");
                    if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out double dAdd))
                    {
                        doubles.Add(dAdd);
                        Console.WriteLine("Елемент додано.");
                    }
                    else Console.WriteLine("Некоректне число.");
                    break;
                case 4:
                    Console.Write("Введіть число double для вилучення: ");
                    if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out double dRem))
                    {
                        Console.WriteLine(doubles.Remove(dRem) ? "Елемент вилучено." : "Елемент не знайдено.");
                    }
                    else Console.WriteLine("Некоректне число.");
                    break;
                case 5:
                    Console.Write("Введіть ціле число int для додавання: ");
                    if (int.TryParse(Console.ReadLine(), out int iAdd))
                    {
                        ints.Add(iAdd);
                        Console.WriteLine("Елемент додано.");
                    }
                    else Console.WriteLine("Некоректне ціле число.");
                    break;
                case 6:
                    Console.Write("Введіть ціле число int для вилучення: ");
                    if (int.TryParse(Console.ReadLine(), out int iRem))
                    {
                        Console.WriteLine(ints.Remove(iRem) ? "Елемент вилучено." : "Елемент не знайдено.");
                    }
                    else Console.WriteLine("Некоректне ціле число.");
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }

        static void SearchElement()
        {
            if (!IsReady()) return;

            Console.WriteLine("1. Пошук у List<string>");
            Console.WriteLine("2. Пошук у List<double>");
            Console.WriteLine("3. Пошук у List<int>");
            Console.Write("Оберіть список: ");

            if (!int.TryParse(Console.ReadLine(), out int op)) return;

            switch (op)
            {
                case 1:
                    Console.Write("Введіть рядок для пошуку: ");
                    string s = Console.ReadLine() ?? "";
                    int sIdx = strings.IndexOf(s);
                    Console.WriteLine(sIdx >= 0 ? $"Знайдено за індексом {sIdx}." : "Не знайдено.");
                    break;
                case 2:
                    Console.Write("Введіть число double для пошуку: ");
                    if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out double d))
                    {
                        int dIdx = doubles.IndexOf(d);
                        Console.WriteLine(dIdx >= 0 ? $"Знайдено за індексом {dIdx}." : "Не знайдено.");
                    }
                    else Console.WriteLine("Некоректне число.");
                    break;
                case 3:
                    Console.Write("Введіть ціле число int для пошуку: ");
                    if (int.TryParse(Console.ReadLine(), out int i))
                    {
                        Console.WriteLine(ints.Contains(i) ? $"Знайдено за індексом {ints.IndexOf(i)}." : "Не знайдено.");
                    }
                    else Console.WriteLine("Некоректне ціле число.");
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }

        static void ShowCountAndItems()
        {
            if (!IsReady()) return;

            Console.WriteLine($"List<string> (Кількість = {strings.Count}): {string.Join(", ", strings)}");
            Console.WriteLine($"List<double> (Кількість = {doubles.Count}): {string.Join(", ", doubles)}");
            Console.WriteLine($"List<int>    (Кількість = {ints.Count}): {string.Join(", ", ints)}");
        }

        static void ClearCollections()
        {
            if (!IsReady()) return;

            strings.Clear();
            doubles.Clear();
            ints.Clear();
            Console.WriteLine("Усі списки очищено.");
            ShowCountAndItems();
        }
    }
}
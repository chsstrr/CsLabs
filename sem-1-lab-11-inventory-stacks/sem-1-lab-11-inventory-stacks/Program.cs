
using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_11_inventory_stacks
{
    public class ItemStack
    {
        public string Item;
        public int Count;

        public ItemStack(string item, int count)
        {
            if (string.IsNullOrWhiteSpace(item))
                throw new ArgumentException("Название предмета не может быть пустым");

            if (count <= 0)
                throw new ArgumentException("Количество должно быть больше нуля");

            Item = item;
            Count = count;
        }

        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            if (a.Item != b.Item)
                throw new InvalidOperationException("Нельзя объединить разные предметы");

            return new ItemStack(a.Item, a.Count + b.Count);
        }

        public static ItemStack operator -(ItemStack a, int count)
        {
            if (count <= 0 || count >= a.Count)
                throw new ArgumentException("Недопустимое количество");

            return new ItemStack(a.Item, a.Count - count);
        }

        public static bool operator ==(ItemStack a, ItemStack b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.Item == b.Item && a.Count == b.Count;
        }

        public static bool operator !=(ItemStack a, ItemStack b)
        {
            return !(a == b);
        }

        public List<ItemStack> Split(int parts)
        {
            if (parts <= 0 || parts > Count)
                throw new ArgumentException("Недопустимое количество частей");

            List<ItemStack> result = new List<ItemStack>();

            int baseCount = Count / parts;
            int remainder = Count % parts;

            for (int i = 0; i < parts; i++)
            {
                int currentCount = baseCount;

                if (i == 0)
                    currentCount += remainder;

                result.Add(new ItemStack(Item, currentCount));
            }

            return result;
        }

        public override string ToString()
        {
            return Item + " x" + Count;
        }

        public override bool Equals(object obj)
        {
            return obj is ItemStack stack && this == stack;
        }

        public override int GetHashCode()
        {
            return Item.GetHashCode() ^ Count.GetHashCode();
        }
    }

    public class Program
    {
        static List<ItemStack> stacks = new List<ItemStack>();

        static void Main(string[] args)
        {
            LoadStacks();

            while (true)
            {
                Console.WriteLine("\n=== ИНВЕНТАРЬ TERRARIA ===");
                Console.WriteLine("1 - Создать стопку");
                Console.WriteLine("2 - Объединить стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить стопки");
                Console.WriteLine("5 - Показать все стопки");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateStack();
                            break;

                        case "2":
                            MergeStacks();
                            break;

                        case "3":
                            SplitStack();
                            break;

                        case "4":
                            CompareStacks();
                            break;

                        case "5":
                            ShowStacks();
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Неверный пункт меню");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }

        static void LoadStacks()
        {
            if (!File.Exists("stacks.txt"))
            {
                Console.WriteLine("Файл stacks.txt не найден");
                return;
            }

            string[] lines = File.ReadAllLines("stacks.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                if (data.Length != 2)
                    continue;

                if (int.TryParse(data[1], out int count))
                {
                    stacks.Add(new ItemStack(data[0], count));
                }
            }

            Console.WriteLine("Инвентарь загружен");
        }

        static void CreateStack()
        {
            Console.Write("Название предмета: ");
            string item = Console.ReadLine();

            Console.Write("Количество: ");
            int count = int.Parse(Console.ReadLine());

            stacks.Add(new ItemStack(item, count));

            Console.WriteLine("Стопка создана");
        }

        static void MergeStacks()
        {
            ShowStacks();

            Console.Write("Номер первой стопки: ");
            int first = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Номер второй стопки: ");
            int second = int.Parse(Console.ReadLine()) - 1;

            if (first < 0 || first >= stacks.Count ||
                second < 0 || second >= stacks.Count ||
                first == second)
            {
                throw new ArgumentException("Неверные номера стопок");
            }

            ItemStack result = stacks[first] + stacks[second];

            stacks[first] = result;
            stacks.RemoveAt(second);

            Console.WriteLine("Результат: " + result);
        }

        static void SplitStack()
        {
            ShowStacks();

            Console.Write("Номер стопки: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index < 0 || index >= stacks.Count)
                throw new ArgumentException("Неверный номер стопки");

            Console.Write("На сколько частей разделить: ");
            int parts = int.Parse(Console.ReadLine());

            List<ItemStack> result = stacks[index].Split(parts);

            stacks.RemoveAt(index);
            stacks.InsertRange(index, result);

            Console.WriteLine("Получившиеся стопки:");

            foreach (ItemStack stack in result)
            {
                Console.WriteLine(stack);
            }
        }

        static void CompareStacks()
        {
            ShowStacks();

            Console.Write("Номер первой стопки: ");
            int first = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Номер второй стопки: ");
            int second = int.Parse(Console.ReadLine()) - 1;

            if (first < 0 || first >= stacks.Count ||
                second < 0 || second >= stacks.Count)
            {
                throw new ArgumentException("Неверный номер стопки");
            }

            if (stacks[first] == stacks[second])
                Console.WriteLine("Стопки одинаковые");
            else
                Console.WriteLine("Стопки разные");
        }

        static void ShowStacks()
        {
            Console.WriteLine("\n=== СОДЕРЖИМОЕ ИНВЕНТАРЯ ===");

            if (stacks.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст");
                return;
            }

            for (int i = 0; i < stacks.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + stacks[i]);
            }
        }
    }
}

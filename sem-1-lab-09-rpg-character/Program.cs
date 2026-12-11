
using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_09_rpg_character
{
    public class Character
    {
        public readonly string Name;
        public readonly string Class;
        public readonly int MaxHealth;

        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public int Strength { get; private set; }
        public int Defense { get; private set; }

        private List<string> inventory = new List<string>();

        public Character(string name, string characterClass, int maxHealth,
            int level, int experience, int gold, int strength, int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");

            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля");

            if (level < 1 || experience < 0 || gold < 0)
                throw new ArgumentException("Некорректные характеристики");

            Name = name;
            Class = characterClass;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Level = level;
            Experience = experience;
            Gold = gold;
            Strength = strength;
            Defense = defense;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
                throw new ArgumentException("Урон не может быть отрицательным");

            Health -= damage;

            if (Health < 0)
                Health = 0;
        }

        public void Heal(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Количество здоровья должно быть положительным");

            Health += amount;

            if (Health > MaxHealth)
                Health = MaxHealth;
        }

        public void AddExperience(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Опыт не может быть отрицательным");

            Experience += amount;
        }

        public void LevelUp()
        {
            Level++;
            Strength += 2;
            Defense += 1;
            MaxHealthField();
        }

        private void MaxHealthField()
        {
            Health = MaxHealth;
        }

        public void AddGold(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество золота не может быть отрицательным");

            Gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount <= 0 || amount > Gold)
                throw new InvalidOperationException("Недостаточно золота или неверная сумма");

            Gold -= amount;
        }

        public void AddItem(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
                throw new InvalidOperationException("Название предмета не может быть пустым");

            inventory.Add(item);
        }

        public void RemoveItem(string item)
        {
            if (!inventory.Remove(item))
                throw new InvalidOperationException("Такого предмета нет в инвентаре");
        }

        public void ShowInventory()
        {
            Console.WriteLine("\nИнвентарь:");

            if (inventory.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст");
                return;
            }

            foreach (string item in inventory)
            {
                Console.WriteLine("- " + item);
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine("\n===== ПЕРСОНАЖ =====");
            Console.WriteLine("Имя: " + Name);
            Console.WriteLine("Класс: " + Class);
            Console.WriteLine("Уровень: " + Level);
            Console.WriteLine("Опыт: " + Experience);
            Console.WriteLine("Здоровье: " + Health + "/" + MaxHealth);
            Console.WriteLine("Золото: " + Gold);
            Console.WriteLine("Сила: " + Strength);
            Console.WriteLine("Защита: " + Defense);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Character player;

            try
            {
                string[] data = File.ReadAllText("character.txt").Trim().Split('|');

                player = new Character(
                    data[0],
                    data[1],
                    int.Parse(data[2]),
                    int.Parse(data[3]),
                    int.Parse(data[4]),
                    int.Parse(data[5]),
                    int.Parse(data[6]),
                    int.Parse(data[7])
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки персонажа: " + ex.Message);
                return;
            }

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== МЕНЮ =====");
                Console.WriteLine("1 - Показать информацию");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("8 - Добавить предмет");
                Console.WriteLine("9 - Удалить предмет");
                Console.WriteLine("10 - Показать инвентарь");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    int amount;

                    switch (choice)
                    {
                        case "1":
                            player.ShowInfo();
                            break;

                        case "2":
                            Console.Write("Введите урон: ");
                            amount = int.Parse(Console.ReadLine());
                            player.TakeDamage(amount);
                            break;

                        case "3":
                            Console.Write("Введите количество здоровья: ");
                            amount = int.Parse(Console.ReadLine());
                            player.Heal(amount);
                            break;

                        case "4":
                            Console.Write("Введите количество опыта: ");
                            amount = int.Parse(Console.ReadLine());
                            player.AddExperience(amount);
                            break;

                        case "5":
                            Console.Write("Введите количество золота: ");
                            amount = int.Parse(Console.ReadLine());
                            player.AddGold(amount);
                            break;

                        case "6":
                            Console.Write("Введите количество золота: ");
                            amount = int.Parse(Console.ReadLine());
                            player.SpendGold(amount);
                            break;

                        case "7":
                            player.LevelUp();
                            Console.WriteLine("Уровень повышен!");
                            break;

                        case "8":
                            Console.Write("Введите название предмета: ");
                            player.AddItem(Console.ReadLine());
                            break;

                        case "9":
                            Console.Write("Введите название предмета: ");
                            player.RemoveItem(Console.ReadLine());
                            break;

                        case "10":
                            player.ShowInventory();
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }
    }
}

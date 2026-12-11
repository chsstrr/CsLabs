
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        public string Login;
        public int Level;
        public int Health;
        public bool IsOnline;

        public Player(string login, int level, int health, bool isOnline)
        {
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Логин: " + Login);
            Console.WriteLine("Уровень: " + Level);
            Console.WriteLine("Здоровье: " + Health);
            Console.WriteLine("Статус: " + (IsOnline ? "В сети" : "Не в сети"));
        }
    }

    public class Program
    {
        static List<Player> players = new List<Player>();
        static Dictionary<string, Player> playersDictionary =
            new Dictionary<string, Player>();

        static void Main(string[] args)
        {
            LoadPlayers();

            while (true)
            {
                Console.WriteLine("\n=== ИГРОВОЙ СЕРВЕР ===");
                Console.WriteLine("1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("7 - Сравнить скорость поиска");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddPlayer();
                        break;

                    case "2":
                        DisconnectPlayer();
                        break;

                    case "3":
                        ShowAllPlayers();
                        break;

                    case "4":
                        FindPlayer();
                        break;

                    case "5":
                        ChangePlayer();
                        break;

                    case "6":
                        ShowPlayerInfo();
                        break;

                    case "7":
                        CompareSearch();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        static void LoadPlayers()
        {
            if (!File.Exists("players.csv"))
            {
                Console.WriteLine("Файл players.csv не найден.");
                return;
            }

            string[] lines = File.ReadAllLines("players.csv");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                if (data.Length != 4)
                    continue;

                string login = data[0];
                int level;
                int health;
                bool isOnline;

                if (!int.TryParse(data[1], out level) ||
                    !int.TryParse(data[2], out health) ||
                    !bool.TryParse(data[3], out isOnline))
                    continue;

                if (playersDictionary.ContainsKey(login))
                    continue;

                Player player = new Player(login, level, health, isOnline);

                players.Add(player);
                playersDictionary.Add(login, player);
            }

            Console.WriteLine("Загружено игроков: " + players.Count);
        }

        static void AddPlayer()
        {
            Console.Write("Введите логин: ");
            string login = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(login))
            {
                Console.WriteLine("Логин не может быть пустым!");
                return;
            }

            if (playersDictionary.ContainsKey(login))
            {
                Console.WriteLine("Игрок с таким логином уже существует!");
                return;
            }

            Console.Write("Введите уровень: ");
            int level;

            if (!int.TryParse(Console.ReadLine(), out level) || level < 1)
            {
                Console.WriteLine("Некорректный уровень!");
                return;
            }

            Console.Write("Введите здоровье: ");
            int health;

            if (!int.TryParse(Console.ReadLine(), out health) ||
                health < 0 || health > 100)
            {
                Console.WriteLine("Некорректное здоровье!");
                return;
            }

            Player player = new Player(login, level, health, true);

            players.Add(player);
            playersDictionary.Add(login, player);

            Console.WriteLine("Игрок успешно подключен!");
        }

        static void DisconnectPlayer()
        {
            Console.Write("Введите логин игрока: ");
            string login = Console.ReadLine();

            if (!playersDictionary.ContainsKey(login))
            {
                Console.WriteLine("Игрок не найден!");
                return;
            }

            Player player = playersDictionary[login];

            player.IsOnline = false;

            Console.WriteLine("Игрок отключен.");
        }

        static void ShowAllPlayers()
        {
            if (players.Count == 0)
            {
                Console.WriteLine("Список игроков пуст.");
                return;
            }

            Console.WriteLine("\n=== СПИСОК ИГРОКОВ ===");

            foreach (Player player in players)
            {
                Console.WriteLine(
                    player.Login + " | Уровень: " + player.Level +
                    " | Здоровье: " + player.Health +
                    " | " + (player.IsOnline ? "В сети" : "Не в сети"));
            }
        }

        static Player FindPlayerByLogin(string login)
        {
            if (playersDictionary.ContainsKey(login))
                return playersDictionary[login];

            return null;
        }

        static void FindPlayer()
        {
            Console.Write("Введите логин: ");
            string login = Console.ReadLine();

            Player player = FindPlayerByLogin(login);

            if (player == null)
            {
                Console.WriteLine("Игрок не найден!");
                return;
            }

            Console.WriteLine("Игрок найден: " + player.Login);
        }

        static void ChangePlayer()
        {
            Console.Write("Введите логин игрока: ");
            string login = Console.ReadLine();

            Player player = FindPlayerByLogin(login);

            if (player == null)
            {
                Console.WriteLine("Игрок не найден!");
                return;
            }

            Console.Write("Введите новый уровень: ");
            int level;

            if (!int.TryParse(Console.ReadLine(), out level) || level < 1)
            {
                Console.WriteLine("Некорректный уровень!");
                return;
            }

            Console.Write("Введите новое здоровье: ");
            int health;

            if (!int.TryParse(Console.ReadLine(), out health) ||
                health < 0 || health > 100)
            {
                Console.WriteLine("Некорректное здоровье!");
                return;
            }

            player.Level = level;
            player.Health = health;

            Console.WriteLine("Характеристики изменены!");
        }

        static void ShowPlayerInfo()
        {
            Console.Write("Введите логин игрока: ");
            string login = Console.ReadLine();

            Player player = FindPlayerByLogin(login);

            if (player == null)
            {
                Console.WriteLine("Игрок не найден!");
                return;
            }

            Console.WriteLine("\n=== ИНФОРМАЦИЯ ОБ ИГРОКЕ ===");
            player.ShowInfo();
        }

        static void CompareSearch()
        {
            if (players.Count == 0)
            {
                Console.WriteLine("Нет игроков для поиска.");
                return;
            }

            Console.Write("Введите логин для проверки: ");
            string login = Console.ReadLine();

            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < 10000; i++)
            {
                players.Find(p => p.Login == login);
            }

            stopwatch.Stop();

            double listTime = stopwatch.Elapsed.TotalMilliseconds;

            stopwatch.Restart();

            for (int i = 0; i < 10000; i++)
            {
                playersDictionary.TryGetValue(login, out Player result);
            }

            stopwatch.Stop();

            double dictionaryTime = stopwatch.Elapsed.TotalMilliseconds;

            Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ПОИСКА ===");
            Console.WriteLine("Количество повторений: 10000");
            Console.WriteLine("Время поиска через List: " + listTime + " мс");
            Console.WriteLine("Время поиска через Dictionary: " + dictionaryTime + " мс");

            if (listTime > dictionaryTime)
                Console.WriteLine("Dictionary работает быстрее.");
            else
                Console.WriteLine("List показал более быстрое время.");
        }
    }
}

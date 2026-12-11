
using System;
using System.Collections.Generic;
using System.IO;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public char Type;

    public Cell(char type)
    {
        Type = type;
    }
}

public struct Player
{
    public Position Position;

    public Player(Position position)
    {
        Position = position;
    }
}

public class MapSnapshot
{
    public Cell[,] Cells;
    public Position PlayerPosition;

    public MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = (Cell[,])cells.Clone();
        PlayerPosition = playerPosition;
    }
}

public class Map
{
    private Cell[,] cells;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public Player Player;

    public Map(int width, int height)
    {
        Width = width;
        Height = height;

        cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                cells[y, x] = new Cell('.');
            }
        }

        Player = new Player(new Position(1, 1));
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        Map map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];

                if (symbol == 'P')
                {
                    map.Player = new Player(new Position(x, y));
                    map.cells[y, x] = new Cell('.');
                }
                else
                {
                    map.cells[y, x] = new Cell(symbol);
                }
            }
        }

        return map;
    }

    public void SetCell(Position position, char type)
    {
        if (IsInside(position))
        {
            if (position.X == Player.Position.X &&
                position.Y == Player.Position.Y)
            {
                Console.WriteLine("Нельзя изменить клетку игрока!");
                return;
            }

            cells[position.Y, position.X] = new Cell(type);
        }
        else
        {
            Console.WriteLine("Координаты вне карты!");
        }
    }

    public bool MovePlayer(Position position)
    {
        if (!IsInside(position))
        {
            Console.WriteLine("Координаты вне карты!");
            return false;
        }

        if (cells[position.Y, position.X].Type == '#')
        {
            Console.WriteLine("Нельзя пройти сквозь стену!");
            return false;
        }

        Player = new Player(position);
        return true;
    }

    private bool IsInside(Position position)
    {
        return position.X >= 0 && position.X < Width &&
               position.Y >= 0 && position.Y < Height;
    }

    public void Show()
    {
        Console.WriteLine();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (x == Player.Position.X &&
                    y == Player.Position.Y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(cells[y, x].Type);
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(cells, Player.Position);
    }

    public void Restore(MapSnapshot snapshot)
    {
        cells = (Cell[,])snapshot.Cells.Clone();
        Player = new Player(snapshot.PlayerPosition);

        Console.WriteLine("Карта восстановлена!");
    }

    public void Save(string path)
    {
        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine(Width + "|" + Height);

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (x == Player.Position.X &&
                        y == Player.Position.Y)
                    {
                        writer.Write('P');
                    }
                    else
                    {
                        writer.Write(cells[y, x].Type);
                    }
                }

                writer.WriteLine();
            }
        }

        Console.WriteLine("Карта сохранена!");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Map map;

        if (File.Exists("map.txt"))
        {
            map = Map.Load("map.txt");
        }
        else
        {
            map = new Map(10, 6);
        }

        MapSnapshot snapshot = map.CreateSnapshot();

        List<MapSnapshot> snapshots = new List<MapSnapshot>();
        snapshots.Add(snapshot);

        while (true)
        {
            Console.WriteLine("=== РЕДАКТОР КАРТ ===");
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Сохранить карту в файл");
            Console.WriteLine("7 - Создать новую карту");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите команду: ");

            string command = Console.ReadLine();

            switch (command)
            {
                case "1":
                    map.Show();
                    break;

                case "2":
                    Console.Write("Введите X: ");
                    int x = int.Parse(Console.ReadLine());

                    Console.Write("Введите Y: ");
                    int y = int.Parse(Console.ReadLine());

                    Console.WriteLine("1 - Земля");
                    Console.WriteLine("2 - Стена");
                    Console.WriteLine("3 - Вода");
                    Console.WriteLine("4 - Лава");
                    Console.Write("Выберите тип клетки: ");

                    string type = Console.ReadLine();

                    char symbol = '.';

                    switch (type)
                    {
                        case "1":
                            symbol = '.';
                            break;
                        case "2":
                            symbol = '#';
                            break;
                        case "3":
                            symbol = '~';
                            break;
                        case "4":
                            symbol = '^';
                            break;
                        default:
                            Console.WriteLine("Неверный тип!");
                            break;
                    }

                    if (type == "1" || type == "2" ||
                        type == "3" || type == "4")
                    {
                        map.SetCell(new Position(x, y), symbol);
                    }

                    break;

                case "3":
                    Console.Write("Введите новую X: ");
                    int newX = int.Parse(Console.ReadLine());

                    Console.Write("Введите новую Y: ");
                    int newY = int.Parse(Console.ReadLine());

                    map.MovePlayer(new Position(newX, newY));
                    break;

                case "4":
                    snapshots.Add(map.CreateSnapshot());
                    Console.WriteLine("Снимок создан! Номер: " +
                                      snapshots.Count);
                    break;

                case "5":
                    Console.WriteLine("Доступные снимки:");

                    for (int i = 0; i < snapshots.Count; i++)
                    {
                        Console.WriteLine((i + 1) + " - Снимок " + (i + 1));
                    }

                    Console.Write("Введите номер снимка: ");
                    int number = int.Parse(Console.ReadLine());

                    if (number >= 1 && number <= snapshots.Count)
                    {
                        map.Restore(snapshots[number - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Такого снимка нет!");
                    }

                    break;

                case "6":
                    map.Save("map.txt");
                    break;

                case "7":
                    Console.Write("Введите ширину: ");
                    int width = int.Parse(Console.ReadLine());

                    Console.Write("Введите высоту: ");
                    int height = int.Parse(Console.ReadLine());

                    if (width > 0 && height > 0)
                    {
                        map = new Map(width, height);
                        snapshots.Clear();
                        snapshots.Add(map.CreateSnapshot());

                        Console.WriteLine("Новая карта создана!");
                    }
                    else
                    {
                        Console.WriteLine("Размеры должны быть больше нуля!");
                    }

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неизвестная команда!");
                    break;
            }
        }
    }
}

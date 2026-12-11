using System;

namespace lab_1_sem_01
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("================================");
            Console.WriteLine("        СОЗДАНИЕ ПРОФИЛЯ");
            Console.WriteLine("================================");

            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите никнейм: ");
            string nickname = Console.ReadLine();

            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Введите любимую игру: ");
            string game = Console.ReadLine();

            Console.Write("Сколько часов вы наиграли в любимую игру: ");
            int hours = int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("          ПРОФИЛЬ ИГРОКА");
            Console.WriteLine("================================");

            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Никнейм: {nickname}");
            Console.WriteLine($"Возраст: {age}");
            Console.WriteLine($"Любимая игра: {game}");
            Console.WriteLine($"Часов в игре: {hours}");

            Console.WriteLine("================================");

        }
    }
}

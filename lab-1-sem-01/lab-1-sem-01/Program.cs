
using System;

namespace laba2;

class Program
{
    static void Main()
    {
        Console.WriteLine("============================================");
        Console.WriteLine("Состояние игрового сервера DarkWorld:");
        Console.WriteLine("============================================");

        int numPlayers = 1250;
        int maxplayerstoday = 2400;
        int maxPlayers = 2000;

        double hightping = 180.45;
        double lowping = 12.37;
        float srping = 45.6f;

        bool serverwork = true;
        string versiongame = "2.5.1";

        int freePlayers = maxPlayers - numPlayers;
        double onlinePercent = (double)numPlayers / maxPlayers * 100;

        Console.WriteLine("------------- Status -------------");
        Console.WriteLine($"Кол-во игроков на сервере: {numPlayers}");
        Console.WriteLine($"Максимальный онлайн за день: {maxplayerstoday}");
        Console.WriteLine($"Максимум игроков на сервере: {maxPlayers}");
        Console.WriteLine($"Свободных мест: {freePlayers}");
        Console.WriteLine($"Загрузка сервера: {onlinePercent:F2}%");
        Console.WriteLine($"Самый высокий пинг: {hightping}");
        Console.WriteLine($"Самый низкий пинг: {lowping}");
        Console.WriteLine($"Средний пинг игроков: {srping}");
        Console.WriteLine($"Сервер работает? {serverwork}");
        Console.WriteLine($"Версия игры: {versiongame}");
        Console.WriteLine("----------------------------------");

        string status = serverwork ? "Работает" : "Не работает";
        Console.WriteLine($"Статус сервера: {status}");
    }
}

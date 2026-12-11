
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    public static void Main(string[] args)
    {
        if (File.Exists("event_server.log"))
        {
            string[] lines = File.ReadAllLines("event_server.log");
            LogEntry[] entries = ParseLog(lines);

            Console.WriteLine("====================================");
            Console.WriteLine("       АНАЛИЗ ЖУРНАЛА СОБЫТИЙ");
            Console.WriteLine("====================================");

            Console.WriteLine("Всего записей: " + entries.Length);

            Console.WriteLine("\nКоличество записей по уровням:");
            Console.WriteLine("Info: " + CountByLevel(entries, "Info"));
            Console.WriteLine("Warning: " + CountByLevel(entries, "Warning"));
            Console.WriteLine("Error: " + CountByLevel(entries, "Error"));
            Console.WriteLine("Fatal: " + CountByLevel(entries, "Fatal"));

            DateTime date = new DateTime(2026, 9, 2);
            LogEntry[] dateEntries = FilterByDate(entries, date);

            Console.WriteLine("\nЗаписей за 02.09.2026: " + dateEntries.Length);

            LogEntry[] serverEntries = FilterByCategory(entries, "Server");
            Console.WriteLine("Записей категории Server: " + serverEntries.Length);

            LogEntry[] errorEntries = FilterByLevel(entries, "Error");
            Console.WriteLine("Записей уровня Error: " + errorEntries.Length);

            LogEntry[] searchResults = Search(entries, "база данных");
            Console.WriteLine("\nРезультатов поиска: " + searchResults.Length);

            Console.WriteLine("\nСостояние сервера:");
            Console.WriteLine(GetServerStatus(entries));

            Console.WriteLine("====================================");
        }
        else
        {
            Console.WriteLine("Файл event_server.log не найден!");
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        if (lines == null)
        {
            return new LogEntry[0];
        }

        LogEntry[] entries = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            entries[i] = ParseLine(lines[i]);
        }

        return entries;
    }

    private static LogEntry ParseLine(string line)
    {
        int firstOpen = line.IndexOf('[');
        int firstClose = line.IndexOf(']', firstOpen);
        int secondOpen = line.IndexOf('[', firstClose);
        int secondClose = line.IndexOf(']', secondOpen);

        LogEntry entry = new LogEntry();

        entry.Timestamp = DateTime.ParseExact(
            line.Substring(0, 23),
            "yyyy-MM-dd HH:mm:ss.fff",
            CultureInfo.InvariantCulture
        );

        entry.Level = line.Substring(
            firstOpen + 1,
            firstClose - firstOpen - 1
        );

        entry.Category = line.Substring(
            secondOpen + 1,
            secondClose - secondOpen - 1
        );

        entry.Message = line.Substring(secondClose + 2);

        return entry;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.IndexOf(
                text,
                StringComparison.OrdinalIgnoreCase
            ) >= 0)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" &&
                entries[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entries[i].Level == "Error")
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }
}

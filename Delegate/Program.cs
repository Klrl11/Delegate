using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрация функции GetMax ===");
        DemonstrateGetMax();

        Console.WriteLine("\n=== Демонстрация поиска файлов ===");
        DemonstrateFileSearch();
    }

    static void DemonstrateGetMax()
    {
        // Тестовые данные
        var files = new List<FileInfo>
        {
            new FileInfo("file1.txt") { Length = 1024 },
            new FileInfo("file2.txt") { Length = 2048 },
            new FileInfo("file3.txt") { Length = 512 }
        };

        // Использование функции расширения
        var largestFile = files.GetMax(f => f.Length);
        Console.WriteLine($"Самый большой файл: {largestFile?.Name}, размер: {largestFile?.Length} байт");

        // Другой пример - поиск самой длинной строки
        var strings = new List<string> { "короткая", "средняя строка", "очень длинная строка" };
        var longestString = strings.GetMax(s => s.Length);
        Console.WriteLine($"Самая длинная строка: '{longestString}'");
    }

    static void DemonstrateFileSearch()
    {
        var searcher = new FileSearcher();

        // Подписываемся на событие
        searcher.FileFound += (sender, e) =>
        {
            Console.WriteLine($"Найден файл: {Path.GetFileName(e.FileName)}");

            // Отменяем поиск после нахождения 5 файлов
            if (e.FileName.Contains("5"))
            {
                Console.WriteLine("Поиск отменен после нахождения файла с цифрой 5 в имени");
                e.CancelSearch = true;
            }
        };

        try
        {
            // Ищем файлы в текущей директории
            searcher.SearchFiles(".");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при поиске файлов: {ex.Message}");
        }
    }
}

// Вспомогательный класс для демонстрации
public class FileInfo
{
    public string Name { get; set; }
    public long Length { get; set; }

    public FileInfo(string name)
    {
        Name = name;
    }
}
using System;
using System.Collections.Generic;
using System.IO;

// Аргументы события для найденного файла
public class FileFoundEventArgs : EventArgs
{
    public string FileName { get; }
    public bool CancelSearch { get; set; }

    public FileFoundEventArgs(string fileName)
    {
        FileName = fileName;
        CancelSearch = false;
    }
}

// Класс для поиска файлов
public class FileSearcher
{
    public event EventHandler<FileFoundEventArgs> FileFound;

    public void SearchFiles(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Директория не найдена: {directoryPath}");

        SearchDirectory(directoryPath);
    }

    private void SearchDirectory(string directory)
    {
        try
        {
            foreach (var file in Directory.GetFiles(directory))
            {
                var args = new FileFoundEventArgs(file);
                OnFileFound(args);

                if (args.CancelSearch)
                    return;
            }

            foreach (var subDirectory in Directory.GetDirectories(directory))
            {
                SearchDirectory(subDirectory);
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Нет доступа к директории: {directory}");
        }
    }

    protected virtual void OnFileFound(FileFoundEventArgs e)
    {
        FileFound?.Invoke(this, e);
    }
}
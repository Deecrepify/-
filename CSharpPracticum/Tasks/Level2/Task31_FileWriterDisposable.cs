using CSharpPracticum.Common;
using System;
using System.IO;

namespace CSharpPracticum.Tasks.Level2;

public class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileWriter(string path) => _writer = new StreamWriter(path);

    public void WriteLine(string text)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(FileWriter));
        _writer.WriteLine(text);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _writer.Dispose();
        _disposed = true;
    }
}

[TaskInfo(31)]
public sealed class Task31_Disposable : ITask
{
    public string Title => "IDisposable + using";
    public string Description => "FileWriter и два вида using";
    public string[] Requirements => new[] { "Классический using", "using var" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 31");

        string path = "demo.txt";

        using (var fw = new FileWriter(path))
        {
            fw.WriteLine("hello");
            fw.WriteLine("from using");
        }

        using var fw2 = new FileWriter(path);
        fw2.WriteLine("appended line");

        Console.WriteLine(File.ReadAllText(path));
    }
}

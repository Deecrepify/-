using CSharpPracticum.Common;
using System;
using System.Diagnostics;
using System.Text;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(17)]
public sealed class Task17_StringBuilderVsConcat : ITask
{
    public string Title => "StringBuilder vs конкатенация";
    public string Description => "Описание задания 17";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 17");

        const int N = 100_000;

        var sw = Stopwatch.StartNew();
        string concat = "";
        for (int i = 0; i < N; i++) concat += i;
        sw.Stop();
        var concatTime = sw.Elapsed;

        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < N; i++) sb.Append(i);
        string built = sb.ToString();
        sw.Stop();
        var sbTime = sw.Elapsed;

        Console.WriteLine($"Конкатенация: {concatTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"StringBuilder: {sbTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"Разница: {(concatTime - sbTime).TotalMilliseconds:F2} мс");
        Console.WriteLine($"Содержимое равно: {concat == built}");
    }
}

using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(23)]
public sealed class Task23_Nullable : ITask
{
    public string Title => "Nullable-типы, ??, ?.";
    public string Description => "Демонстрация nullable и операторов";
    public string[] Requirements => new[] { "FindValue", "??", "?.", "HasValue/Value" };

    private sealed class User { public string? Name { get; set; } }

    private static readonly Dictionary<string, int> Db = new()
    {
        ["one"] = 1,
        ["two"] = 2
    };

    public void Run()
    {
        Console.WriteLine("TODO: Task 23");

        int a = FindValue("one") ?? -1;
        int b = FindValue("missing") ?? -1;
        Console.WriteLine($"one -> {a}, missing -> {b}");

        User? user = null;
        Console.WriteLine($"user?.Name = '{user?.Name ?? "(null)"}'");
        user = new User { Name = "Alice" };
        Console.WriteLine($"user?.Name = '{user?.Name}'");

        int? found = FindValue("two");
        if (found.HasValue)
            Console.WriteLine($"two -> {found.Value}");
        else
            Console.WriteLine("two not found");

        int? none = FindValue("zzz");
        Console.WriteLine($"zzz hasValue = {none.HasValue}");
    }

    private static int? FindValue(string key)
        => Db.TryGetValue(key, out var v) ? v : null;
}

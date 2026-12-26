using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(18)]
public sealed class Task18_TryParseVsTryCatch : ITask
{
    public string Title => "TryParse vs try/catch";
    public string Description => "Описание задания 18";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 18");

        foreach (var s in new[] { "123", "abc" })
        {
            bool ok1 = TryParseMethod(s, out int v1);
            bool ok2 = ParseWithTryCatch(s, out int v2);
            Console.WriteLine($"'{s}': TryParse -> {ok1} ({v1}); try/catch -> {ok2} ({v2})");
        }
    }

    private static bool TryParseMethod(string input, out int value)
        => int.TryParse(input, out value);

    private static bool ParseWithTryCatch(string input, out int value)
    {
        try
        {
            value = int.Parse(input);
            return true;
        }
        catch (FormatException)
        {
            value = 0;
            return false;
        }
        catch (OverflowException)
        {
            value = 0;
            return false;
        }
    }
}
    

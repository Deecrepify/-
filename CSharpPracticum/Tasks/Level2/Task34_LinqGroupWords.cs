using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(34)]
public sealed class Task34_LinqGroupWords : ITask
{
    public string Title => "LINQ: группировка слов по первой букве";
    public string Description => "GroupBy(w => w[0]) + сортировка";
    public string[] Requirements => new[] { "10+ слов", "Группы по буквам" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 34");

        var words = new List<string>
        {
            "apple", "banana", "avocado", "berry", "cherry",
            "apricot", "blueberry", "cranberry", "almond", "banana"
        };

        var groups = words
            .GroupBy(w => char.ToUpper(w[0]))
            .OrderBy(g => g.Key);

        foreach (var g in groups)
        {
            var sorted = g.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"{g.Key}: {string.Join(", ", sorted)}");
        }
    }
}

using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(28)]
public sealed class Task28_PointEquals : ITask
{
    public string Title => "Equals и GetHashCode для Point";
    public string Description => "Описание задания 28";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 28");
        Console.WriteLine("TODO: Task 28");

        var set = new HashSet<Point>();
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        var p3 = new Point(3, 4);

        Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
        Console.WriteLine($"Add p1: {set.Add(p1)}");
        Console.WriteLine($"Add p2 (dup): {set.Add(p2)}");
        Console.WriteLine($"Add p3: {set.Add(p3)}");
        Console.WriteLine($"HashSet Count = {set.Count}");
    }
}

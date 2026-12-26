using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public class Point : IEquatable<Point>
{
    public int X { get; }
    public int Y { get; }
    public Point(int x, int y) { X = x; Y = y; }

    public bool Equals(Point? other)
        => other is not null && X == other.X && Y == other.Y;

    public override bool Equals(object? obj) => Equals(obj as Point);
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public override string ToString() => $"({X},{Y})";
}

[TaskInfo(28)]
public sealed class Task28_PointEqualsHash : ITask
{
    public string Title => "Equals / GetHashCode для Point";
    public string Description => "Проверка HashSet<Point>";
    public string[] Requirements => new[] { "IEquatable<Point>", "Дубликат" };

    public void Run()
    {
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

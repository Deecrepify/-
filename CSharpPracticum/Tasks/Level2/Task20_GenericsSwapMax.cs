using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(20)]
public sealed class Task20_GenericsSwapMax : ITask
{
    public string Title => "Обобщения: Swap<T>, Max<T>";
    public string Description => "Swap без ограничений, Max с IComparable<T>";
    public string[] Requirements => new[] { "int, string, double" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 20");

        int i1 = 3, i2 = 7;
        Swap(ref i1, ref i2);
        Console.WriteLine($"int: Swap -> {i1},{i2}; Max -> {Max(3, 7)}");

        string s1 = "apple", s2 = "banana";
        Swap(ref s1, ref s2);
        Console.WriteLine($"string: Swap -> {s1},{s2}; Max -> {Max("apple", "banana")}");

        double d1 = 1.5, d2 = 2.5;
        Swap(ref d1, ref d2);
        Console.WriteLine($"double: Swap -> {d1},{d2}; Max -> {Max(1.5, 2.5)}");
    }

    private static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);

    private static T Max<T>(T a, T b) where T : IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;
}

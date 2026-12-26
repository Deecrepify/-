using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(22)]
public sealed class Task22_ParamsOverload : ITask
{
    public string Title => "params-метод + перегрузка";
    public string Description => "Сумма с params и перегрузкой";
    public string[] Requirements => new[] { "Sum(1,2,3)", "Sum(new[]{1,2,3})", "Sum() == 0" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 22");

        Console.WriteLine(Sum(1, 2, 3));
        Console.WriteLine(Sum(new[] { 1, 2, 3 }));
        Console.WriteLine(Sum(new List<int> { 1, 2, 3 }));
        Console.WriteLine(Sum());
    }

    private static int Sum(params int[] numbers) => numbers.Sum();
    private static int Sum(IEnumerable<int> numbers) => numbers.Sum();
}

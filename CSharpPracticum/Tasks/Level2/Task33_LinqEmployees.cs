using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

public class Employee
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public string Department { get; set; } = "";
    public override string ToString() => $"{Name} ({Department}) {Salary}";
}

[TaskInfo(33)]
public sealed class Task33_LinqEmployees : ITask
{
    public string Title => "LINQ: сотрудники";
    public string Description => "Топ-3, средняя зарплата по отделу, фильтр";
    public string[] Requirements => new[] { "10+ сотрудников", "3 LINQ-запроса" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 33");

        var employees = new List<Employee>
        {
            new() { Name="Ann",    Age=25, Salary=50000,  Department="IT" },
            new() { Name="Bob",    Age=35, Salary=80000,  Department="IT" },
            new() { Name="Charlie",Age=28, Salary=60000,  Department="HR" },
            new() { Name="Diana",  Age=42, Salary=90000,  Department="HR" },
            new() { Name="Eve",    Age=31, Salary=70000,  Department="IT" },
            new() { Name="Frank",  Age=45, Salary=100000, Department="Sales" },
            new() { Name="Grace",  Age=22, Salary=45000,  Department="Sales" },
            new() { Name="Hank",   Age=38, Salary=75000,  Department="HR" },
            new() { Name="Ivy",    Age=29, Salary=55000,  Department="IT" },
            new() { Name="Jack",   Age=33, Salary=85000,  Department="Sales" }
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (var e in employees.OrderByDescending(e => e.Salary).Take(3))
            Console.WriteLine($"  {e}");

        Console.WriteLine("\nСредняя зарплата по отделу:");
        foreach (var g in employees.GroupBy(e => e.Department))
            Console.WriteLine($"  {g.Key}: {g.Average(x => x.Salary):F2}");

        Console.WriteLine("\nСотрудники старше 30:");
        foreach (var e in employees.Where(e => e.Age > 30))
            Console.WriteLine($"  {e}");
    }
}

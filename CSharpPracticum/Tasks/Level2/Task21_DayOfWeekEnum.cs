using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

[TaskInfo(21)]
public sealed class Task21_EnumDays : ITask
{
    public string Title => "enum дни недели";
    public string Description => "IsWeekend и GetRussianName";
    public string[] Requirements => new[] { "Все 7 дней" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 21");

        foreach (DayOfWeek d in Enum.GetValues(typeof(DayOfWeek)))
            Console.WriteLine($"{GetRussianName(d),-14} выходной: {IsWeekend(d)}");
    }

    private static bool IsWeekend(DayOfWeek d)
        => d == DayOfWeek.Saturday || d == DayOfWeek.Sunday;

    private static string GetRussianName(DayOfWeek d) => d switch
    {
        DayOfWeek.Monday => "Понедельник",
        DayOfWeek.Tuesday => "Вторник",
        DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг",
        DayOfWeek.Friday => "Пятница",
        DayOfWeek.Saturday => "Суббота",
        DayOfWeek.Sunday => "Воскресенье",
        _ => "?"
    };
}

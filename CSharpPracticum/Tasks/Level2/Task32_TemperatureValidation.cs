using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public class Temperature
{
    private double _celsius;
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value), "Температура не может быть ниже абсолютного нуля");
            _celsius = value;
        }
    }
    public double Fahrenheit => _celsius * 9 / 5 + 32;
}

[TaskInfo(32)]
public sealed class Task32_TemperatureValidation : ITask
{
    public string Title => "Свойства с валидацией (Temperature)";
    public string Description => "Проверка в set, вычисляемое Fahrenheit";
    public string[] Requirements => new[] { "Не ниже -273.15", "ArgumentOutOfRangeException" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 32");

        var t = new Temperature();
        t.Celsius = 25;
        Console.WriteLine($"C={t.Celsius}, F={t.Fahrenheit}");

        try
        {
            t.Celsius = -300;
        }
        catch (ArgumentOutOfRangeException e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine($"C={t.Celsius}, F={t.Fahrenheit}");
    }
}

using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public interface IShape
{
    double Area();
    double Perimeter();
}

public class Circle : IShape
{
    public double Radius { get; }
    public Circle(double r) => Radius = r;
    public double Area() => Math.PI * Radius * Radius;
    public double Perimeter() => 2 * Math.PI * Radius;
    public override string ToString() => $"Circle(r={Radius})";
}

public class Rectangle : IShape
{
    public double W { get; }
    public double H { get; }
    public Rectangle(double w, double h) { W = w; H = h; }
    public double Area() => W * H;
    public double Perimeter() => 2 * (W + H);
    public override string ToString() => $"Rectangle({W}x{H})";
}

public class Triangle : IShape
{
    public double A, B, C;
    public Triangle(double a, double b, double c) { A = a; B = b; C = c; }
    public double Perimeter() => A + B + C;
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }
    public override string ToString() => $"Triangle({A},{B},{C})";
}

[TaskInfo(25)]
public sealed class Task25_ShapesSort : ITask
{
    public string Title => "Интерфейс IShape + сортировка фигур";
    public string Description => "Сортировка по площади";
    public string[] Requirements => new[] { "List<IShape> из 5+ фигур", "Сортировка" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 25");

        var shapes = new List<IShape>
        {
            new Circle(2),
            new Rectangle(3, 4),
            new Triangle(3, 4, 5),
            new Circle(1),
            new Rectangle(2, 2)
        };

        Console.WriteLine("До сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s}: area={s.Area():F2}");

        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));

        Console.WriteLine("\nПосле сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s}: area={s.Area():F2}");
    }
}

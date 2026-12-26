using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public abstract class Animal
{
    public string Name { get; }
    protected Animal(string name) => Name = name;
    public abstract string MakeSound();
    public override string ToString() => $"{GetType().Name} '{Name}' says {MakeSound()}";
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override string MakeSound() => "Woof";
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override string MakeSound() => "Meow";
}

public class Bird : Animal
{
    public Bird(string name) : base(name) { }
    public override string MakeSound() => "Tweet";
    public void Fly() => Console.WriteLine($"{Name} is flying!");
}

[TaskInfo(24)]
public sealed class Task24_OopAnimals : ITask
{
    public string Title => "ООП: Animal → Dog/Cat/Bird";
    public string Description => "Иерархия животных и полиморфизм";
    public string[] Requirements => new[] { "Абстрактный Animal", "List<Animal>" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 24");

        var animals = new List<Animal>
        {
            new Dog("Rex"),
            new Cat("Murka"),
            new Bird("Chirp")
        };

        foreach (var a in animals)
        {
            Console.WriteLine(a);
            if (a is Bird bird) bird.Fly();
        }
    }
}

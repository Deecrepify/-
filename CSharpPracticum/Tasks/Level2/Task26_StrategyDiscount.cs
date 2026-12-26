using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public interface IDiscountStrategy { decimal Apply(decimal price); }
public class NoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price; }
public class VipDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.9m; }
public class PromoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.8m; }

public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;
    public PriceCalculator(IDiscountStrategy strategy) => _strategy = strategy;
    public decimal Calculate(decimal price) => _strategy.Apply(price);
}

[TaskInfo(26)]
public sealed class Task26_StrategyDiscount : ITask
{
    public string Title => "Паттерн «Стратегия» (скидки)";
    public string Description => "Калькулятор скидок";
    public string[] Requirements => new[] { "Три стратегии", "PriceCalculator" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 26");

        decimal price = 1000m;
        var strategies = new IDiscountStrategy[]
        {
            new NoDiscount(),
            new VipDiscount(),
            new PromoDiscount()
        };

        foreach (var s in strategies)
            Console.WriteLine($"{s.GetType().Name}: {price} -> {new PriceCalculator(s).Calculate(price)}");
    }
}

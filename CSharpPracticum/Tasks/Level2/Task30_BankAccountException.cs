using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public class InsufficientFundsException : Exception
{
    public decimal Balance { get; }
    public decimal Requested { get; }
    public InsufficientFundsException(decimal balance, decimal requested)
        : base($"Недостаточно средств: баланс {balance}, запрошено {requested}")
    {
        Balance = balance;
        Requested = requested;
    }
}

public class BankAccount
{
    private decimal _balance;
    public decimal Balance => _balance;
    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount > _balance) throw new InsufficientFundsException(_balance, amount);
        _balance -= amount;
    }
}

[TaskInfo(30)]
public sealed class Task30_BankAccount : ITask
{
    public string Title => "BankAccount + свой Exception";
    public string Description => "Свой класс InsufficientFundsException";
    public string[] Requirements => new[] { "Deposit/Withdraw", "Исключение" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 30");

        var acc = new BankAccount();
        acc.Deposit(100m);
        Console.WriteLine($"Баланс: {acc.Balance}");
        acc.Withdraw(30m);
        Console.WriteLine($"Баланс после снятия: {acc.Balance}");

        try
        {
            acc.Withdraw(1000m);
        }
        catch (InsufficientFundsException e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }
        Console.WriteLine($"Итоговый баланс: {acc.Balance}");
    }
}

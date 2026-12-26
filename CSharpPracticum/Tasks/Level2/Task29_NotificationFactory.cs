using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public enum NotificationType { Email, Sms, Push }
public interface INotification { void Send(string message); }
public class EmailNotification : INotification { public void Send(string message) => Console.WriteLine($"[Email] {message}"); }
public class SmsNotification : INotification { public void Send(string message) => Console.WriteLine($"[SMS] {message}"); }
public class PushNotification : INotification { public void Send(string message) => Console.WriteLine($"[Push] {message}"); }

public static class NotificationFactory
{
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

[TaskInfo(29)]
public sealed class Task29_FactoryNotifications : ITask
{
    public string Title => "Паттерн «Фабрика» (уведомления)";
    public string Description => "Фабрика уведомлений по enum";
    public string[] Requirements => new[] { "Email, Sms, Push", "NotificationFactory.Create" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 29");

        foreach (NotificationType t in Enum.GetValues(typeof(NotificationType)))
            NotificationFactory.Create(t).Send($"Hello via {t}");
    }
}

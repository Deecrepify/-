using CSharpPracticum.Common;
using System;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(16)]
public sealed class Task16_StringExtensions : ITask
{
    public string Title => "Методы расширения для string";
    public string Description => "Extension-методы IsPalindrome, WordCount, ReverseString";
    public string[] Requirements => new[] { "Статический класс StringExtensions", "Вызов как \"abc\".ReverseString()" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 16");

        Console.WriteLine("А роза упала на лапу Азора".IsPalindrome());
        Console.WriteLine("Hello world from C#".WordCount());
        Console.WriteLine("abc".ReverseString());
    }
}

public static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        if (string.IsNullOrEmpty(s)) return true;
        var cleaned = new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        for (int i = 0, j = cleaned.Length - 1; i < j; i++, j--)
            if (cleaned[i] != cleaned[j]) return false;
        return true;
    }

    public static int WordCount(this string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        return s.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static string ReverseString(this string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}

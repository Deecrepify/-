using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(19)]
public sealed class Task19_MyStackAndQueue : ITask
{
    public string Title => "Свой стек/очередь на массиве";
    public string Description => "Описание задания 19";
    public string[] Requirements => new[] { "Требование 1", "Требование 2" };

    public void Run()
    {
        Console.WriteLine("TODO: Task 19");

        var stack = new MyStack<int>();
        for (int i = 1; i <= 6; i++) stack.Push(i);
        Console.WriteLine($"Stack Count={stack.Count}, Peek={stack.Peek()}");
        while (!stack.IsEmpty) Console.Write(stack.Pop() + " ");
        Console.WriteLine();
        try { stack.Pop(); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }

        var queue = new MyQueue<int>();
        for (int i = 1; i <= 6; i++) queue.Enqueue(i);
        Console.WriteLine($"Queue Count={queue.Count}, Peek={queue.Peek()}");
        while (!queue.IsEmpty) Console.Write(queue.Dequeue() + " ");
        Console.WriteLine();
        try { queue.Dequeue(); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
    }
}

public class MyStack<T>
{
    private T[] _items = new T[4];
    private int _count;
    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void Push(T item)
    {
        if (_count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_count++] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[--_count];
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[_count - 1];
    }
}

public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head, _tail, _count;
    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void Enqueue(T item)
    {
        if (_count == _items.Length)
        {
            var bigger = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
                bigger[i] = _items[(_head + i) % _items.Length];
            _items = bigger;
            _head = 0;
            _tail = _count;
        }
        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        _count++;
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        var v = _items[_head];
        _head = (_head + 1) % _items.Length;
        _count--;
        return v;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        return _items[_head];
    }
}

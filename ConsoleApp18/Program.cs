using System;

public class MyStack<T>
{
    private T[] _items;
    private int _top;
    private const int DefaultCapacity = 10;

    public MyStack() : this(DefaultCapacity) { }

    public MyStack(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Місткість має бути додатною");
        _items = new T[capacity];
        _top = 0;
    }

    public bool IsEmpty() => _top == 0;

    public void Push(T item)
    {
        if (_top == _items.Length)
        {
            Array.Resize(ref _items, _items.Length * 2);
        }
        _items[_top] = item;
        _top++;
    }

    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек порожній, неможливо вилучити елемент");
        _top--;
        T value = _items[_top];
        _items[_top] = default(T)!;
        return value;
    }

    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек порожній");
        return _items[_top - 1];
    }

    public int Count => _top;
}

public class MyQueue
{
    private int[] _items;
    private int _front;
    private int _rear;
    private int _count;
    private const int DefaultCapacity = 10;

    public MyQueue() : this(DefaultCapacity) { }

    public MyQueue(int capacity)
    {
        _items = new int[capacity];
        _front = 0;
        _rear = -1;
        _count = 0;
    }

    public bool IsEmpty() => _count == 0;

    public void Enqueue(int value)
    {
        if (_count == _items.Length)
        {
            int newSize = _items.Length * 2;
            int[] newArray = new int[newSize];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[(_front + i) % _items.Length];
            }
            _items = newArray;
            _front = 0;
            _rear = _count - 1;
        }
        _rear = (_rear + 1) % _items.Length;
        _items[_rear] = value;
        _count++;
    }

    public int Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Черга порожня");
        int value = _items[_front];
        _front = (_front + 1) % _items.Length;
        _count--;
        return value;
    }

    public int Count => _count;
}

public class MyList
{
    private int[] _items;
    private int _count;
    private const int DefaultCapacity = 10;

    public MyList() : this(DefaultCapacity) { }

    public MyList(int capacity)
    {
        _items = new int[capacity];
        _count = 0;
    }

    public bool IsEmpty() => _count == 0;

    public void Add(int value)
    {
        if (_count == _items.Length)
            Array.Resize(ref _items, _items.Length * 2);
        _items[_count] = value;
        _count++;
    }

    public bool Remove(int value)
    {
        int index = FindIndex(value);
        if (index == -1) return false;
        for (int i = index; i < _count - 1; i++)
            _items[i] = _items[i + 1];
        _count--;
        return true;
    }

    private int FindIndex(int value)
    {
        for (int i = 0; i < _count; i++)
            if (_items[i] == value) return i;
        return -1;
    }

    public int Find(int value)
    {
        int idx = FindIndex(value);
        return idx != -1 ? _items[idx] : throw new InvalidOperationException("Елемент не знайдено");
    }

    public int Count => _count;

    public void PrintAll()
    {
        Console.Write("Список: ");
        for (int i = 0; i < _count; i++)
            Console.Write(_items[i] + " ");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Автор: Кустков Ерік (група БІКСб 2.25.4.0-д)\n");
        Console.WriteLine("========== Практична робота №7 ==========\n");

        DemonstrateStacks();
        DemonstrateQueue();
        DemonstrateList();

        Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
        Console.ReadKey();
    }

    static void DemonstrateStacks()
    {
        Console.WriteLine("--- ЗАВДАННЯ 1, 2 : СТЕК (власна узагальнена реалізація) ---");

        Console.WriteLine("\n1. Стек для чисел (власний клас MyStack<int>):");
        MyStack<int> intStack = new MyStack<int>();
        intStack.Push(10);
        intStack.Push(20);
        intStack.Push(30);
        Console.WriteLine($"Вилучено: {intStack.Pop()}");
        Console.WriteLine($"Вилучено: {intStack.Pop()}");
        Console.WriteLine($"Стек порожній? {intStack.IsEmpty()}");
        Console.WriteLine($"Верхівка: {intStack.Peek()}");

        Console.WriteLine("\n2. Стек для слів (MyStack<string>):");
        MyStack<string> stringStack = new MyStack<string>();
        stringStack.Push("яблуко");
        stringStack.Push("груша");
        stringStack.Push("слива");
        Console.WriteLine($"Вилучено слово: {stringStack.Pop()}");
        Console.WriteLine($"Вилучено слово: {stringStack.Pop()}");
        Console.WriteLine($"Ще одне вилучення: {stringStack.Pop()}");
        Console.WriteLine($"Стек порожній? {stringStack.IsEmpty()}");

        Console.WriteLine("\n3. Готовий Stack<string> з .NET (альтернатива для завдання 2):");
        var builtInStack = new System.Collections.Generic.Stack<string>();
        builtInStack.Push("C#");
        builtInStack.Push("Java");
        builtInStack.Push("Python");
        Console.WriteLine($"Pop: {builtInStack.Pop()}");
        Console.WriteLine($"Pop: {builtInStack.Pop()}");

        // ========== ЗАВДАННЯ 5 : УЗАГАЛЬНЕНИЙ СТЕК (явна демонстрація) ==========
        Console.WriteLine("\n--- ЗАВДАННЯ 5 : УЗАГАЛЬНЕНИЙ СТЕК (MyStack<T>) з різними типами ---");

        MyStack<double> doubleStack = new MyStack<double>();
        doubleStack.Push(3.14);
        doubleStack.Push(2.718);
        doubleStack.Push(1.414);
        Console.WriteLine($"Стек double (верхівка = {doubleStack.Peek()}), вилучаємо: {doubleStack.Pop()}, залишилось {doubleStack.Count}");

        MyStack<char> charStack = new MyStack<char>();
        charStack.Push('A');
        charStack.Push('B');
        charStack.Push('C');
        Console.WriteLine($"Стек char, вилучено: {charStack.Pop()}, вилучено: {charStack.Pop()}, стек порожній? {charStack.IsEmpty()}");

        MyStack<bool> boolStack = new MyStack<bool>();
        boolStack.Push(true);
        boolStack.Push(false);
        Console.WriteLine($"Стек bool, вилучено: {boolStack.Pop()}, залишилось: {boolStack.Count}");
    }

    static void DemonstrateQueue()
    {
        Console.WriteLine("\n--- ЗАВДАННЯ 3 : ЧЕРГА (MyQueue) ---");
        MyQueue queue = new MyQueue();
        queue.Enqueue(5);
        queue.Enqueue(15);
        queue.Enqueue(25);
        Console.WriteLine($"Вилучено з черги: {queue.Dequeue()}");
        Console.WriteLine($"Вилучено з черги: {queue.Dequeue()}");
        Console.WriteLine($"Черга порожня? {queue.IsEmpty()}");
        Console.WriteLine($"Ще вилучення: {queue.Dequeue()}");
        Console.WriteLine($"Черга порожня? {queue.IsEmpty()}");
    }

    static void DemonstrateList()
    {
        Console.WriteLine("\n--- ЗАВДАННЯ 4 : СПИСОК (MyList) ---");
        MyList list = new MyList();
        list.Add(100);
        list.Add(200);
        list.Add(300);
        list.PrintAll();
        Console.WriteLine($"Знайти 200: {list.Find(200)}");
        list.Remove(200);
        Console.Write("Після видалення 200: ");
        list.PrintAll();
        Console.WriteLine($"Список порожній? {list.IsEmpty()}");
        list.Remove(100);
        list.Remove(300);
        Console.WriteLine($"Після видалення всіх: порожній? {list.IsEmpty()}");
    }
}
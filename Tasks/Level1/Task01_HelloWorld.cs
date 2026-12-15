using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task01_HelloWorld : ITask
{
    public string Title => "Задание 1. Hello, World";
    public string Description => "вывести приветствие и текущую дату";
    public string[] Requirements => new[]
    {
        "Использовать Console.WriteLine",
        "Вывести DateTime.Now в формате dd.MM.yyyy",
        "Вывести две строки: приветствие и дату"
    };

    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine($"Текущая дата: {DateTime.Now:dd.MM.yyyy}");
    }
}

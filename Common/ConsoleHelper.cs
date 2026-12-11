using System;

namespace CSharpPracticum.Common;

public static class ConsoleHelper
{
    public static void ShowTaskHeader(ITask task)
    {
        Console.Clear();
        Console.WriteLine(new string('=', 50));
        Console.WriteLine(task.Title);
        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Описание:\n  {task.Description}\n");
        Console.WriteLine("Требования:");
        foreach (var req in task.Requirements)
            Console.WriteLine($"  - {req}");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("[запуск решения...]\n");
    }

    public static void Pause()
    {
        Console.WriteLine("\nНажмите Enter для возврата в меню...");
        Console.ReadLine();
    }
}

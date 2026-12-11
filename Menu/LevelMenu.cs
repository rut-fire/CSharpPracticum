using System;
using System.Collections.Generic;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

public static class LevelMenu
{
    public static void Show(string title, List<ITask> tasks)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"--- {title} ---");

            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i].Title}");
            }
            Console.WriteLine($"{tasks.Count + 1}. Назад\n");

            Console.Write("Выберите задание: ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (int.TryParse(input, out int choice))
            {
                if (choice == tasks.Count + 1) break; 

                if (choice >= 1 && choice <= tasks.Count)
                {
                    ITask task = tasks[choice - 1];
                    ConsoleHelper.ShowTaskHeader(task);
                    task.Run();
                    ConsoleHelper.Pause();
                }
            }
        }
    }
}
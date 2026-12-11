using System;
using System.Collections.Generic;
using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;

namespace CSharpPracticum.Menu;

public class MenuRunner
{
    // Список заданий Первого Уровня (сюда просто добавляем новые задания через запятую)
    private readonly List<ITask> _level1Tasks = new()
    {
        new Task01_HelloWorld()
    };

    private readonly List<ITask> _level2Tasks = new();
    private readonly List<ITask> _level3Tasks = new();

    public void Start()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход\n");
            Console.Write("Выберите уровень: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            if (choice is "4" or "0" or "q") break;

            if (choice == "1") LevelMenu.Show("Уровень 1: Базовый", _level1Tasks);
            else if (choice == "2") LevelMenu.Show("Уровень 2: Средний", _level2Tasks);
            else if (choice == "3") LevelMenu.Show("Уровень 3: Продвинутый", _level3Tasks);
        }
    }
}


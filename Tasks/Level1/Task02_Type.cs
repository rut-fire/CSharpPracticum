using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task02_Type: ITask
    {
        public string Title => "Задание 2. Типы переменных";
        public string Description => "объявить переменные всех примитивных типов и вывести их значения и типы";
        public string[] Requirements => new[]
        {
        "Объявить минимум: int, long, double, float, decimal, bool, char, string",
        "Для каждой переменной вывести значение и GetType().Name",
        "decimal — с суффиксом m, float — с f"
        };

        public void Run()
        {
            int i = 42;
            long l = 10000000000L;
            double d = 3.14159;
            float f = 2.718f;
            decimal dec = 99.99m;
            bool b = true;
            char c = 'A';
            string s = "Hello C#";

            Console.WriteLine($"i = {i} ({i.GetType().Name})");
            Console.WriteLine($"l = {l} ({l.GetType().Name})");
            Console.WriteLine($"d = {d} ({d.GetType().Name})");
            Console.WriteLine($"f = {f} ({f.GetType().Name})");
            Console.WriteLine($"dec = {dec} ({dec.GetType().Name})");
            Console.WriteLine($"b = {b} ({b.GetType().Name})");
            Console.WriteLine($"c = {c} ({c.GetType().Name})");
            Console.WriteLine($"s = {s} ({s.GetType().Name})");
        }
    }
}

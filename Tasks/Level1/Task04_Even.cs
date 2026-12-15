using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    internal class Task04_Even: ITask
    {
        public string Title => "Задание 4. Чётность числа";
        public string Description => "определить, чётное ли введённое число";
        public string[] Requirements => new[]
        {
        "Способ 1: через % 2 == 0",
        "Способ 2: через тернарный оператор ? :",
        "Оба способа реализовать отдельными методами",
        "Вывести результат обоих способов"
        };
        static bool IsEvenModulo(int n) => n % 2 == 0;
        static bool IsEvenTernary(int n) => (n % 2 == 0) ? true : false;
        public void Run()
        {
            int num = 8;
            Console.WriteLine($"Число: {num}");
            Console.WriteLine($"Способ 1 (%): {IsEvenModulo(num)}");
            Console.WriteLine($"Способ 2 (? :): {IsEvenTernary(num)}");
        }
    }
}

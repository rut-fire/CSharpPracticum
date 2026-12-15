using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
public class Task03_Calculate: ITask
    {
        public string Title => "Задание 3. Деление на ноль";
        public string Description => "принимать два числа и оператор (+ - * /), выводить результат";
        public string[] Requirements => new[]
        {
        "Оператор обрабатывать через switch",
        "При делении на ноль — вывести сообщение об ошибке, не ронять приложение",
        "Некорректный оператор — вывести «Неизвестная операция»",
        "Ввод чисел — через double.Parse или TryParse"
        };

        public void Run()
        {
            Console.Write("Введите первое число: ");
            if (!double.TryParse(Console.ReadLine(), out double a)) return;

            Console.Write("Введите операцию (+ - * /): ");
            var op = Console.ReadLine();

            Console.Write("Введите второе число: ");
            if (!double.TryParse(Console.ReadLine(), out double b)) return;

            switch (op)
            {
                case "+": Console.WriteLine($"Результат: {a + b}"); break;
                case "-": Console.WriteLine($"Результат: {a - b}"); break;
                case "*": Console.WriteLine($"Результат: {a * b}"); break;
                case "/":
                    if (b == 0) Console.WriteLine("Ошибка: деление на ноль!");
                    else Console.WriteLine($"Результат: {a / b}");
                    break;
                default: Console.WriteLine("Неизвестная операция"); break;
            }
        }
    }
}

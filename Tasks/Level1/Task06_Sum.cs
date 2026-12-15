using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task06_Sum: ITask
    {
        public string Title => "Задание 6. Сумма цифр числа (строка + арифметика)";
        public string Description => "найти сумму цифр введённого числа (например, 1234 → 10)";
        public string[] Requirements => new[]
        {
        "Способ 1 (строка): число → ToString() → пройти по символам → int.Parse каждой цифры",
        "Способ 2 (арифметика): цикл while (n > 0) { sum += n % 10; n /= 10; }",
        "Оба способа оформить отдельными методами",
        "Отрицательные числа — брать модуль"
        };
        static int SumDigitsString(int n)
        {
            n = Math.Abs(n);
            int sum = 0;
            foreach (char c in n.ToString()) sum += int.Parse(c.ToString());
            return sum;
        }

        static int SumDigitsMath(int n)
        {
            n = Math.Abs(n);
            int sum = 0;
            while (n > 0)
            {
                sum += n % 10;
                n /= 10;
            }
            return sum;
        }
        public void Run()
        {
            int[] tests = { 1234, -567, 9 };
            foreach (int num in tests)
            {
                Console.WriteLine($"Число {num}: Строка = {SumDigitsString(num)}, Арифметика = {SumDigitsMath(num)}");
            }
        }
    }
}

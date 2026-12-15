using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task07_String:ITask
    {
        public string Title => "Задание 7. Реверс строки без LINQ";
        public string Description => "перевернуть введённую строку";
        public string[] Requirements => new[]
        {
        "Не использовать Array.Reverse и LINQ",
        "Реализовать через цикл for от конца к началу (или через char[] и swap)",
        "Пустая строка и строка из одного символа — обрабатываются корректно"
        };
        static string ReverseString(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            char[] chars = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                chars[i] = text[text.Length - 1 - i];
            }
            return new string(chars);
        }

        public void Run()
        {
            Console.WriteLine(ReverseString("abc"));
            Console.WriteLine(ReverseString("a"));
            Console.WriteLine(ReverseString(""));
        }
    }
}

using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task12_Palindrom:ITask
    {
        public string Title => "Задание 12. Палиндром (без учёта регистра/пробелов)";
        public string Description => "проверить, является ли строка палиндромом";
        public string[] Requirements => new[]
        {
        "Игнорировать регистр (ToLower/ToUpper)",
        "Игнорировать пробелы и знаки пунктуации (или хотя бы пробелы)",
        "Не использовать LINQ Reverse",
        "Пустая строка и строка из одного символа — палиндром"
        };
        static bool IsPalindrome(string text)
        {
            if (string.IsNullOrEmpty(text)) return true;
            string clean = "";
            foreach (char c in text.ToLower()) if (char.IsLetterOrDigit(c)) clean += c;

            int l = 0, r = clean.Length - 1;
            while (l < r)
            {
                if (clean[l] != clean[r]) return false;
                l++; r--;
            }
            return true;
        }
        public void Run()
        {
            Console.WriteLine(IsPalindrome("А роза упала на лапу Азора"));
            Console.WriteLine(IsPalindrome("hello"));
        }
    }
}

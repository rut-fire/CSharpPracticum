using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task13_Dictionary:ITask
    {
        public string Title => "Задание 13. Счётчик вхождений слов в тексте (Dictionary)";
        public string Description => "посчитать, сколько раз каждое слово встречается в тексте";
        public string[] Requirements => new[]
        {
        "Использовать Dictionary<string, int>",
        "Разбить текст на слова (по пробелам и знакам пунктуации)",
        "Привести слова к нижнему регистру",
        "Вывести пары «слово → количество», отсортированные по убыванию количества"
        };

        public void Run()
        {
            string text = "Привет, мир! Привет всем. Мир прекрасен, привет!";
            char[] sep = { ' ', '.', ',', '!', '?', ';', ':', '-', '\n', '\r' };
            string[] words = text.ToLower().Split(sep, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> dict = new Dictionary<string, int>();
            foreach (var w in words)
            {
                if (dict.ContainsKey(w)) dict[w]++;
                else dict[w] = 1;
            }

            foreach (var pair in dict.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"{pair.Key} -> {pair.Value}");
            }
        }
    }
}

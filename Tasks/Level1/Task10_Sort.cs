using CSharpPracticum.Common;
using System;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task10_Sort:ITask
    {
        public string Title => "Задание 10. Сортировка пузырьком + вставками";
        public string Description => "отсортировать массив двумя алгоритмами";
        public string[] Requirements => new[]
        {
        "Реализовать BubbleSort и InsertionSort отдельными методами",
        "Оба — без LINQ и Array.Sort",
        "Замерить время каждого через Stopwatch на массиве 10 000 элементов",
        "Вывести оба времени"
        };
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j] > arr[j + 1])
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
        }

        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i], j = i - 1;
                while (j >= 0 && arr[j] > key) { arr[j + 1] = arr[j]; j--; }
                arr[j + 1] = key;
            }
        }
        public void Run()
        {
            int[] a1 = new int[10000], a2 = new int[10000];
            Random rnd = new Random();
            for (int i = 0; i < 10000; i++) a1[i] = a2[i] = rnd.Next(1, 100000);

            var sw1 = Stopwatch.StartNew(); BubbleSort(a1); sw1.Stop();
            var sw2 = Stopwatch.StartNew(); InsertionSort(a2); sw2.Stop();

            Console.WriteLine($"BubbleSort: {sw1.ElapsedMilliseconds} ms, InsertionSort: {sw2.ElapsedMilliseconds} ms");
        }
    }
}

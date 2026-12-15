using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task09_Arrays:ITask
    {
        public string Title => "Задание 9. Массивы: min/max/sum/avg";
        public string Description => "для массива чисел найти минимум, максимум, сумму и среднее";
        public string[] Requirements => new[]
        {
        "Заполнить массив (например, случайными числами 1–100, размер 20)",
        "Реализовать без LINQ (Min/Max/Sum/Average запрещены)",
        "Оформить 4 отдельных метода",
        "ОПустой массив — обработать (вернуть ошибку или 0, но не падать)"
        };
        static int GetMin(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;
            int min = arr[0]; foreach (int x in arr) if (x < min) min = x; return min;
        }
        static int GetMax(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;
            int max = arr[0]; foreach (int x in arr) if (x > max) max = x; return max;
        }
        static int GetSum(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;
            int sum = 0; foreach (int x in arr) sum += x; return sum;
        }
        static double GetAvg(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;
            return (double)GetSum(arr) / arr.Length;
        }
        public void Run()
        {
            int[] numbers = new int[20];
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++) numbers[i] = rnd.Next(1, 101);

            Console.WriteLine($"Min: {GetMin(numbers)}, Max: {GetMax(numbers)}, Sum: {GetSum(numbers)}, Avg: {GetAvg(numbers):F2}");
        }
    }
}

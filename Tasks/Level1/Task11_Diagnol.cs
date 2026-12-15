using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1
{
    public class Task11_Diagnol:ITask
    {
        public string Title => "Задание 11. Диагональ матрицы N×N";
        public string Description => "найти сумму элементов главной диагонали матрицы N×N";
        public string[] Requirements => new[]
        {
        "Размер N вводится пользователем (минимум 2)",
        "Матрица заполняется случайными числами",
        "Сумма считается без LINQ, в одном цикле for",
        "Вывести саму матрицу и сумму"
        };

        public void Run()
        {
            int n = 3;
            int[,] matrix = new int[n, n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = rnd.Next(1, 10);
                    Console.Write($"{matrix[i, j],3}");
                }
                Console.WriteLine();
            }

            int sum = 0;
            for (int i = 0; i < n; i++) sum += matrix[i, i];
            Console.WriteLine($"Сумма диагонали: {sum}");
        }
    }
}

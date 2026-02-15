using System;
using System.Globalization;

namespace Task3_MaxMatrix
{
    class Program
    {
        static void Main(string[] args)
        {
            // Русский
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

            // по зд: Исходная матрица MxN из нулей и единиц
            int[,] matrix = {
                { 0, 0, 1, 0, 1, 1 },
                { 0, 1, 1, 1, 0, 0 },
                { 0, 0, 1, 1, 1, 1 },
                { 1, 1, 0, 1, 1, 1 },
                { 1, 1, 1, 1, 1, 1 },
                { 1, 1, 0, 1, 1, 1 },
                { 1, 0, 1, 1, 1, 1 },
                { 1, 1, 1, 0, 1, 1 }
            };

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // Таблица динамического программирования 
            // T[i,j] хранит размер максимального квадрата с правым нижним углом в (i,j)
            int[,] T = new int[rows, cols];
            int maxResult = 0;

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            // Основной цикл построения таблицы
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // Если в ячейке 0, то квадрат прерывается
                    if (matrix[i, j] == 0)
                    {
                        T[i, j] = 0;
                    }
                    else
                    {
                        // Для первой строки и первого столбца граничное условие
                        if (i == 0 || j == 0)
                        {
                            T[i, j] = 1;
                        }
                        else
                        {
                            // по зд: минимум из трех максимумов (верхнего, левого и диагонального) + 1 
                            int minNeighbors = Math.Min(T[i - 1, j], T[i, j - 1]);
                            minNeighbors = Math.Min(minNeighbors, T[i - 1, j - 1]);

                            T[i, j] = minNeighbors + 1;
                        }

                        // Обновляем глобальный максимум, если нашли квадрат больше
                        if (T[i, j] > maxResult)
                        {
                            maxResult = T[i, j];
                        }
                    }
                }
            }

            Console.WriteLine();
            // по зд: Вывести размер матрицы (максимальной)
            Console.WriteLine("Размер максимальной квадратной матрицы из единиц: " + maxResult);

            Console.ReadKey();
        }

        // Вспомогательный метод для вывода
        static void PrintMatrix(int[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write(m[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
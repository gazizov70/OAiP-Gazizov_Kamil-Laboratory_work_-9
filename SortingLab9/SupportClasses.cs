using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace SortingLab9
{
    public interface IStrategy
    {
        void Algorithm(int[] mas, bool flag = true);
    }

    public static class SortingData
    {
        public static int Comparisons;
        public static int Permutations;
        public static Stopwatch Timer = new Stopwatch();
        public static RichTextBox LogBox;
        public static StringBuilder FullLog = new StringBuilder();

        public static void Reset()
        {
            Comparisons = 0;
            Permutations = 0;
            Timer.Reset();
            FullLog.Clear();
            LogBox?.Document.Blocks.Clear();
        }

        public static void AddComparisonInfo(int first, int second)
        {
            Comparisons++;
            FullLog.AppendLine($"Сравниваем {first} и {second}");
        }

        public static void AddPermutationInfo(int first, int second)
        {
            Permutations++;
            FullLog.AppendLine($"Перестановка {first} и {second}");
        }

        public static void AddItems(int[] array, int firstIdx = -1, int secondIdx = -1, int limit = -1)
        {
            int n = limit > 0 && limit <= array.Length ? limit : array.Length;
            string line = "";
            for (int i = 0; i < n; i++)
            {
                if (i == firstIdx || i == secondIdx)
                    line += $"[{array[i]}] ";
                else
                    line += $"{array[i]} ";
            }
            string trimmedLine = line.TrimEnd();
            FullLog.AppendLine(trimmedLine);
            LogBox?.AppendText(trimmedLine + Environment.NewLine);
        }

        public static void LogMessage(string message)
        {
            FullLog.AppendLine(message);
        }
    }

    public class Context
    {
        public IStrategy ContextStrategy { get; set; }
        public static int[] Array { get; set; }

        public Context(IStrategy strategy) => ContextStrategy = strategy;
        public Context() { }

        public void ExecuteAlgorithm(bool flag = true) => ContextStrategy?.Algorithm(Array, flag);
    }

    public class BitonicSortStrategy : IStrategy
    {
        public void Algorithm(int[] array, bool flag = true)
        {
            SortingData.Reset();
            SortingData.Timer.Start();
            SortingData.LogMessage("Начата битонная сортировка");
            SortingData.LogMessage($"Исходный массив: {string.Join(" ", array)}");

            int n = array.Length;
            int originalN = n;
            int power = 1;
            while (power < n) power <<= 1;
            if (power != n)
            {
                SortingData.LogMessage($"Размер массива ({n}) не является степенью двойки. Дополняем до {power} элементами int.MaxValue.");
                int[] temp = new int[power];
                Array.Copy(array, temp, n);
                for (int i = n; i < power; i++) temp[i] = int.MaxValue;
                Context.Array = temp;
                array = temp;
                n = power;
            }

            BitonicSort(array, 0, n, true, originalN);

            if (originalN != n)
            {
                int[] result = new int[originalN];
                Array.Copy(array, result, originalN);
                Context.Array = result;
            }

            SortingData.Timer.Stop();
            SortingData.LogMessage($"Сортировка завершена. Время: {SortingData.Timer.Elapsed}");
        }

        private void BitonicSort(int[] arr, int low, int cnt, bool dir, int limit)
        {
            if (cnt > 1)
            {
                int k = cnt / 2;
                BitonicSort(arr, low, k, true, limit);
                BitonicSort(arr, low + k, k, false, limit);
                BitonicMerge(arr, low, cnt, dir, limit);
            }
        }

        private void BitonicMerge(int[] arr, int low, int cnt, bool dir, int limit)
        {
            if (cnt > 1)
            {
                int k = cnt / 2;
                for (int i = low; i < low + k; i++)
                {
                    SortingData.AddComparisonInfo(arr[i], arr[i + k]);
                    if ((dir && arr[i] > arr[i + k]) || (!dir && arr[i] < arr[i + k]))
                    {
                        SortingData.AddPermutationInfo(arr[i], arr[i + k]);
                        int temp = arr[i];
                        arr[i] = arr[i + k];
                        arr[i + k] = temp;
                    }
                    SortingData.AddItems(arr, i, i + k, limit);
                }
                BitonicMerge(arr, low, k, dir, limit);
                BitonicMerge(arr, low + k, k, dir, limit);
            }
        }
    }

    public class LsdRadixSortStrategy : IStrategy
    {
        public void Algorithm(int[] array, bool flag = true)
        {
            SortingData.Reset();
            SortingData.Timer.Start();
            SortingData.LogMessage("Начата LSD поразрядная сортировка");
            SortingData.LogMessage($"Исходный массив: {string.Join(" ", array)}");
            SortingData.AddItems(array);

            if (array.Length == 0) return;

            int max = array.Max();
            int exp = 1;
            int radix = 10;
            int n = array.Length;
            int[] output = new int[n];

            while (max / exp > 0)
            {
                SortingData.LogMessage($"\nПроход по разряду {exp} (цифра разряда)");
                int[] count = new int[radix];

                for (int i = 0; i < n; i++)
                {
                    int digit = (array[i] / exp) % radix;
                    count[digit]++;
                }

                for (int d = 0; d < radix; d++)
                    if (count[d] > 0)
                        SortingData.LogMessage($"  Цифра {d}: {count[d]} элементов");

                for (int i = 1; i < radix; i++)
                    count[i] += count[i - 1];

                for (int i = n - 1; i >= 0; i--)
                {
                    int digit = (array[i] / exp) % radix;
                    output[count[digit] - 1] = array[i];
                    count[digit]--;
                }

                for (int i = 0; i < n; i++)
                    array[i] = output[i];

                SortingData.LogMessage($"Массив после прохода по разряду {exp}:");
                SortingData.AddItems(array);
                exp *= radix;
            }

            SortingData.Timer.Stop();
            SortingData.LogMessage($"Сортировка завершена. Время: {SortingData.Timer.Elapsed}");
        }
    }
}
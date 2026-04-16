using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;

namespace SortingLab9
{
    public partial class AnalysisWindow : Window
    {
        public class AnalysisResult
        {
            public int Size { get; set; }
            public string Algorithm { get; set; }
            public int Comparisons { get; set; }
            public int Permutations { get; set; }
            public string Time { get; set; }
        }

        public ObservableCollection<AnalysisResult> Results { get; set; } = new ObservableCollection<AnalysisResult>();

        public AnalysisWindow()
        {
            InitializeComponent();
            ResultsDataGrid.ItemsSource = Results;
        }

        private void StartAnalysisButton_Click(object sender, RoutedEventArgs e)
        {
            Results.Clear();
            AnalysisTextBox.Clear();
            StartAnalysisButton.IsEnabled = false;

            int[] sizes = { 10, 100, 150 };
            Random rand = new Random();
            StringBuilder analysisText = new StringBuilder();
            analysisText.AppendLine("Анализ производительности:");
            analysisText.AppendLine("==========================");

            foreach (int size in sizes)
            {
                int[] original = Enumerable.Range(0, size).Select(_ => rand.Next(0, 1000)).ToArray();

                // Битонная сортировка
                int[] bitonicArray = (int[])original.Clone();
                var bitonicStrategy = new BitonicSortStrategy();
                var bitonicMetrics = MeasureSort(bitonicStrategy, bitonicArray);
                Results.Add(new AnalysisResult
                {
                    Size = size,
                    Algorithm = "Битонная",
                    Comparisons = bitonicMetrics.Comparisons,
                    Permutations = bitonicMetrics.Permutations,
                    Time = bitonicMetrics.Time.ToString(@"hh\:mm\:ss\.fff")
                });

                // LSD поразрядная
                int[] lsdArray = (int[])original.Clone();
                var lsdStrategy = new LsdRadixSortStrategy();
                var lsdMetrics = MeasureSort(lsdStrategy, lsdArray);
                Results.Add(new AnalysisResult
                {
                    Size = size,
                    Algorithm = "LSD поразрядная",
                    Comparisons = lsdMetrics.Comparisons,
                    Permutations = lsdMetrics.Permutations,
                    Time = lsdMetrics.Time.ToString(@"hh\:mm\:ss\.fff")
                });

                analysisText.AppendLine($"\nРазмер {size}:");
                analysisText.AppendLine($"  Битонная    : сравнений {bitonicMetrics.Comparisons}, перестановок {bitonicMetrics.Permutations}, время {bitonicMetrics.Time.TotalMilliseconds:F2} мс");
                analysisText.AppendLine($"  LSD         : сравнений {lsdMetrics.Comparisons}, перестановок {lsdMetrics.Permutations}, время {lsdMetrics.Time.TotalMilliseconds:F2} мс");
            }

            var bestBySize = Results.GroupBy(r => r.Size)
                                    .Select(g => new
                                    {
                                        Size = g.Key,
                                        Best = g.OrderBy(r => TimeSpan.Parse(r.Time)).First()
                                    });
            analysisText.AppendLine("\nВывод:");
            foreach (var item in bestBySize)
            {
                analysisText.AppendLine($"  Для массива из {item.Size} элементов наиболее эффективен метод: {item.Best.Algorithm}");
            }

            AnalysisTextBox.Text = analysisText.ToString();
            StartAnalysisButton.IsEnabled = true;
        }

        private (int Comparisons, int Permutations, TimeSpan Time) MeasureSort(IStrategy strategy, int[] array)
        {
            SortingData.Reset();
            SortingData.Timer.Start();
            strategy.Algorithm(array, true);
            SortingData.Timer.Stop();
            return (SortingData.Comparisons, SortingData.Permutations, SortingData.Timer.Elapsed);
        }
    }
}
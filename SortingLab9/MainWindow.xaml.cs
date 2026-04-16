using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace SortingLab9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SortingData.LogBox = LogRichTextBox;
            Context.Array = new int[0];
            UpdateArrayDisplay();
        }

        private void UpdateArrayDisplay()
        {
            ArrayTextBlock.Text = "Массив: " + string.Join(", ", Context.Array);
        }

        private void UpdateStatistics()
        {
            ComparisonsTextBlock.Text = $"Сравнений: {SortingData.Comparisons}";
            PermutationsTextBlock.Text = $"Перестановок: {SortingData.Permutations}";
            TimeTextBlock.Text = $"Время: {SortingData.Timer.Elapsed:mm\\:ss\\:fff}";
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            Context.Array = Enumerable.Range(0, 10).Select(_ => rand.Next(0, 100)).ToArray();
            UpdateArrayDisplay();
            SortingData.Reset();
            UpdateStatistics();
            StatusTextBlock.Text = "Сгенерирован новый массив из 10 элементов";
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(openFileDialog.FileName);
                    char[] separators = { ' ', ',', ';' };
                    Context.Array = content.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(int.Parse)
                                          .ToArray();
                    UpdateArrayDisplay();
                    SortingData.Reset();
                    UpdateStatistics();
                    StatusTextBlock.Text = $"Загружен массив из {Context.Array.Length} элементов";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, SortingData.FullLog.ToString());
                    StatusTextBlock.Text = "Полный отчёт сохранён в файл";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            if (Context.Array == null || Context.Array.Length == 0)
            {
                MessageBox.Show("Массив пуст!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SortingData.Reset();
            IStrategy strategy = BitonicSortRadio.IsChecked == true
                ? new BitonicSortStrategy()
                : new LsdRadixSortStrategy();

            Context context = new Context(strategy);
            context.ExecuteAlgorithm();

            UpdateArrayDisplay();
            UpdateStatistics();
            StatusTextBlock.Text = "Сортировка выполнена";
        }

        private void CompareButton_Click(object sender, RoutedEventArgs e)
        {
            AnalysisWindow analysisWindow = new AnalysisWindow();
            analysisWindow.Owner = this;
            analysisWindow.ShowDialog();
        }
    }
}
using Libb13;
using LibMas;
using Microsoft.Win32;
using System;
using System.Windows;

namespace практ2
{
    
    public partial class MainWindow : Window
    {
        
        private int[,] mas = new int[0, 0];

        
        public MainWindow()
        {
            InitializeComponent();
        }

       
        private void FillRandomClick(object sender, RoutedEventArgs e)
        {
            mas = new int[4, 4];
            ArrayHelper.FillRandom2D(mas, 0, 20);
            dataGrid.ItemsSource = VisualArray.ToDataTable2D(mas).DefaultView;
            resultBox.Text = "";
        }

        
        private void ClearClick(object sender, RoutedEventArgs e)
        {
            mas = new int[0, 0];
            dataGrid.ItemsSource = null;
            resultBox.Text = "";
        }

        
        private void SolveClick(object sender, RoutedEventArgs e)
        {
            if (mas.Length == 0)
            {
                MessageBox.Show("Матрица пуста. Заполните данные.", "Ошибка");
                return;
            }

            int result = Calculator13.FindMinInSortedRows(mas);

            if (result == 0)
            {
                resultBox.Text = "Упорядоченных строк нет. Результат: 0";
            }
            else
            {
                resultBox.Text = "Минимальный среди элементов упорядоченных строк: " + result;
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            
            if (mas.Length == 0)
            {
                MessageBox.Show("Матрица пуста. Нечего сохранять.", "Ошибка");
                return;
            }

           
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстовый файл|*.txt";
            sfd.Title = "Сохранить матрицу";

            
            if (sfd.ShowDialog() == true)
            {
                
                ArrayHelper.SaveToFile2D(mas, sfd.FileName);
                MessageBox.Show("Матрица сохранена в файл: " + sfd.FileName, "Успех");
            }
        }

        
        private void OpenClick(object sender, RoutedEventArgs e)
        {
            
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Текстовый файл|*.txt";
            ofd.Title = "Открыть матрицу";

           
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    
                    mas = ArrayHelper.LoadFromFile2D(ofd.FileName);
                    
                    dataGrid.ItemsSource = VisualArray.ToDataTable2D(mas).DefaultView;
                    resultBox.Text = "";
                    MessageBox.Show("Матрица загружена из файла.", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке файла: " + ex.Message, "Ошибка");
                }
            }
        }


        private void AboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №2\n" +
                "Вариант 13 (II подгруппа)\n" +
                "Задание: Дана матрица M×N. Найти минимальный среди элементов " +
                "тех строк, которые упорядочены по возрастанию или убыванию.\n\n" +
                "Разработчик: Черная Мария Ильинична\n" +
                "Группа: ИСП-31",
                "О программе");
        }

 
        private void ExitClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
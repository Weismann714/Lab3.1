using System;
using System.Globalization;
using System.Windows;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private Worker CreateWorker()
        {
            string surname = TxtSurname.Text.Trim();
            if (string.IsNullOrEmpty(surname))
                throw new ArgumentException("Введите фамилию работника");

            string salaryText = TxtSalary.Text.Replace(',', '.').Trim();
            if (!decimal.TryParse(salaryText, NumberStyles.Any,
                                  CultureInfo.InvariantCulture, out decimal salary)
                || salary < 0)
                throw new ArgumentException("Некорректное значение оклада");

            if (!int.TryParse(TxtHireYear.Text, out int hireYear)
                || hireYear < 1900 || hireYear > DateTime.Now.Year)
                throw new ArgumentException(
                    "Некорректный год поступления (от 1900 до текущего)");

            return new Worker(surname, salary, hireYear);
        }

        private void BtnExperience_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Worker worker = CreateWorker();
                TxtResult.Text = "Стаж работы: " +
                                 worker.CalculateExperience() + " лет";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDays_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Worker worker = CreateWorker();
                TxtResult.Text = "Дней с поступления: " +
                                 worker.DaysSinceHire().ToString("N0") + " дн.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Worker worker = CreateWorker();
                TxtResult.Text =
                    "Информация о работнике:\n" +
                    "Фамилия:            " + worker.Surname + "\n" +
                    "Оклад:              " + worker.Salary.ToString("N2") + " руб.\n" +
                    "Год поступления:    " + worker.HireYear + "\n" +
                    "Стаж работы:        " + worker.CalculateExperience() + " лет\n" +
                    "Дней с поступления: " + worker.DaysSinceHire().ToString("N0") + " дн.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TxtSurname.Text = "";
            TxtSalary.Text = "";
            TxtHireYear.Text = "";
            TxtResult.Text = "Введите данные и нажмите кнопку.";
        }
    }
}

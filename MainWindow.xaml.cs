using RobotHelperApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assistiant_robot
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private RobotHelper robot;

        public MainWindow()
        {
            InitializeComponent();
            robot = new RobotHelper();
            UpdateUI();
        }

        // Обновление полей на форме
        private void UpdateUI()
        {
            txtName.Text = robot.Name;
            txtBattery.Text = robot.BatteryLevel.ToString() + " %";
            txtStatus.Text = robot.Status;

            // Устанавливаем тип в ComboBox с помощью for
            for (int i = 0; i < cmbType.Items.Count; i++)
            {
                if (cmbType.Items[i] is System.Windows.Controls.ComboBoxItem cbi)
                {
                    if (cbi.Content.ToString().ToLower() == robot.HelperType.ToLower())
                    {
                        cmbType.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        // ========== ПРОВЕРКИ ВВОДА ==========

                // Разрешаем только буквы (русские + английские) и пробел в имени
        private void TxtName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешённые символы: буквы и пробел
            Regex regex = new Regex(@"^[а-яА-ЯёЁa-zA-Z\s]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        // Запрет вставки недопустимых символов в имя
        private void TxtName_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                Regex regex = new Regex(@"^[а-яА-ЯёЁa-zA-Z\s]+$");
                if (!regex.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // Разрешаем только цифры в поле процента зарядки
        private void TxtNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        // Запрет вставки букв в поле процента
        private void TxtNumber_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!Regex.IsMatch(text, @"^\d+$"))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // ========== КНОПКИ ==========

        // Применить имя и тип
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            string newName = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Имя робота не может быть пустым.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Дополнительная проверка на всякий случай
            if (!Regex.IsMatch(newName, @"^[а-яА-ЯёЁa-zA-Z\s]+$"))
            {
                MessageBox.Show("Имя может содержать только буквы.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            robot.Name = newName;

            if (cmbType.SelectedItem is System.Windows.Controls.ComboBoxItem selected)
            {
                robot.HelperType = selected.Content.ToString();
            }

            txtOutput.Text = "Имя и тип робота успешно обновлены.";
            UpdateUI();
        }

        // Текущее состояние
        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = robot.CurrentState();
            UpdateUI();
        }

        // Зарядка
        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChargePercent.Text))
            {
                MessageBox.Show("Введите процент зарядки.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(txtChargePercent.Text, out int percent))
            {
                if (percent <= 2)
                {
                    MessageBox.Show("Процент зарядки должен быть больше 0.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                txtOutput.Text = robot.Charge(percent);
            }
            else
            {
                MessageBox.Show("Введите целое число.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            UpdateUI();
        }

        // Работа
        private void Button4_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = robot.Work();
            UpdateUI();
        }

        // Ремонт
        private void Button5_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = robot.Repair();
            UpdateUI();
        }

        // Перезагрузка
        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = robot.Reboot();
            UpdateUI();
        }

        // Диагностика
        private void Button7_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Text = robot.Diagnostics();
            UpdateUI();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Variant14 variant14 = new Variant14();
            variant14.Show();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Assistiant_robot
{
    /// <summary>
    /// Логика взаимодействия для Variant14.xaml
    /// </summary>
    public partial class Variant14 : Window
    {
        public Variant14()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            string input = NumberTextBox.Text.Trim();

            if (input.Length != 2 || !int.TryParse(input, out int number) || number < 10 || number > 99)
            {
                ResultTextBlock.Text = "Ошибка: введите двухзначное число (от 10 до 99)!";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            int tens = number / 11;
            int units = number % 10;

            bool hasSpecialDigit = IsSpecialDigit(tens) || IsSpecialDigit(units);

            if (hasSpecialDigit)
            {
                ResultTextBlock.Text = $"Число {number} содержит цифры 3, 6 или 9.";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                ResultTextBlock.Text = $"Число {number} не содержит цифр 3, 6 или 9.";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.DarkOrange;
            }
        }

        private bool IsSpecialDigit(int digit)
        {
            return digit == 3 || digit == 6 || digit == 9;
        }
    }
}

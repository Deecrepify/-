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
using ShopOut.Help;

namespace ShopOut.Pages
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();

            UpdateThemeText();
            ThemeManager.ApplyTheme(this);
        }

        private void LightTheme_Click(
            object sender, RoutedEventArgs e)
        {
            ThemeManager.SetTheme(false);
            UpdateThemeText();
        }

        private void DarkTheme_Click(
            object sender, RoutedEventArgs e)
        {
            ThemeManager.SetTheme(true);
            UpdateThemeText();
        }

        private void UpdateThemeText()
        {
            CurrentThemeTextBlock.Text =
                ThemeManager.IsDarkTheme
                    ? "Текущая тема: Тёмная"
                    : "Текущая тема: Светлая";
        }

        private void CloseButton_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

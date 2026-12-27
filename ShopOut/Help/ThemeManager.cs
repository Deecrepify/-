using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ShopOut.Help
{
    public static class ThemeManager
    {
        public static bool IsDarkTheme { get; private set; } = false;

        public static void SetTheme(bool dark)
        {
            IsDarkTheme = dark;
            ApplyThemeToAllWindows();
        }

        public static void ApplyThemeToAllWindows()
        {
            foreach (Window window in Application.Current.Windows)
            {
                ApplyTheme(window);
            }
        }

        public static void ApplyTheme(Window window)
        {
            if (window == null)
                return;

            Color background = IsDarkTheme
                ? Color.FromRgb(30, 34, 45)
                : Color.FromRgb(241, 244, 249);

            Color panel = IsDarkTheme
                ? Color.FromRgb(43, 48, 62)
                : Colors.White;

            Color foreground = IsDarkTheme
                ? Color.FromRgb(235, 238, 245)
                : Color.FromRgb(35, 42, 55);

            Color secondary = IsDarkTheme
                ? Color.FromRgb(175, 184, 200)
                : Color.FromRgb(90, 100, 115);

            window.Background = new SolidColorBrush(background);

            ApplyToElement(window, background, panel, foreground, secondary);
        }

        private static void ApplyToElement(
            DependencyObject parent,
            Color background,
            Color panel,
            Color foreground,
            Color secondary)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < count; i++)
            {
                DependencyObject child =
                    VisualTreeHelper.GetChild(parent, i);

                if (child is TextBlock textBlock)
                {
                    if (textBlock.Foreground != null &&
                        textBlock.Foreground.ToString() != "#FFFFFFFF")
                    {
                        textBlock.Foreground =
                            new SolidColorBrush(foreground);
                    }
                }
                else if (child is TextBox textBox)
                {
                    textBox.Background = new SolidColorBrush(panel);
                    textBox.Foreground = new SolidColorBrush(foreground);
                    textBox.BorderBrush = new SolidColorBrush(secondary);
                }
                else if (child is ComboBox comboBox)
                {
                    comboBox.Background = new SolidColorBrush(panel);
                    comboBox.Foreground = new SolidColorBrush(foreground);
                }
                else if (child is DataGrid dataGrid)
                {
                    dataGrid.Background = new SolidColorBrush(panel);
                    dataGrid.Foreground = new SolidColorBrush(foreground);
                    dataGrid.RowBackground = new SolidColorBrush(panel);
                    dataGrid.AlternatingRowBackground =
                        new SolidColorBrush(background);
                }
                else if (child is Border border)
                {
                    if (border.Background != null &&
                        border.Background.ToString() != "#FF263B80")
                    {
                        border.Background = new SolidColorBrush(panel);
                    }
                }
                else if (child is Button button)
                {
                    button.Foreground = IsDarkTheme
                        ? Brushes.White
                        : new SolidColorBrush(foreground);
                }

                ApplyToElement(
                    child,
                    background,
                    panel,
                    foreground,
                    secondary);
            }
        }
    }
}


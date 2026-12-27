using ShopOut.Help;
using ShopOut.Mod;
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

namespace ShopOut.Pages
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();

            CartDataGrid.ItemsSource = CartManager.Items;

            CartManager.Items.CollectionChanged +=
                (s, e) => UpdateTotal();

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalTextBlock.Text =
                "Итого: " + CartManager.GetTotal().ToString("N0") + " ₽";
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            CartItem selectedItem =
                CartDataGrid.SelectedItem as CartItem;

            if (selectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            CartManager.Remove(selectedItem);
            UpdateTotal();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Корзина уже пуста!");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите очистить корзину?",
                "Очистка корзины",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                CartManager.Clear();
                UpdateTotal();
            }
        }

        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            CartDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            CartDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Ваша корзина пуста!");
                return;
            }

            foreach (CartItem item in CartManager.Items)
            {
                if (item.Quantity < 1)
                {
                    MessageBox.Show(
                        "Количество товара должно быть не меньше 1!");
                    return;
                }
            }

            CheckoutWindow checkoutWindow = new CheckoutWindow();
            checkoutWindow.Owner = this;
            checkoutWindow.ShowDialog();

            UpdateTotal();
        }
    }
}



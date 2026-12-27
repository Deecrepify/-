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
using System.Data;
using System.Data.SqlClient;
using ShopOut.Help;

namespace ShopOut.Pages
{
    public partial class AdminWindow : Window
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        public AdminWindow()
        {
            InitializeComponent();

            if (SessionManager.Role != "Администратор")
            {
                MessageBox.Show("Доступ запрещён.");
                Close();
                return;
            }

            LoadProducts();
            LoadOrders();
            LoadUsers();
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT p.ProductID, p.ProductName, p.Description,
                               p.Price, c.CategoryName
                        FROM Products p
                        LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                        WHERE p.IsActive = 1
                        ORDER BY p.ProductID DESC";

                    DataTable table = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(table);
                    }

                    ProductsGrid.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров:\n" + ex.Message);
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT OrderID, UserID, OrderDate, TotalAmount, Status
                        FROM Orders
                        ORDER BY OrderDate DESC";

                    DataTable table = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(table);
                    }

                    OrdersGrid.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов:\n" + ex.Message);
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT UserID, Login, FullName, Email, Phone
                        FROM Users
                        ORDER BY UserID";

                    DataTable table = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(table);
                    }

                    UsersGrid.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей:\n" + ex.Message);
            }
        }

        private void RefreshProducts_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void RefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            ProductWindow window = new ProductWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selected = ProductsGrid.SelectedItem as DataRowView;

            if (selected == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            int productID = Convert.ToInt32(selected["ProductID"]);

            ProductWindow window = new ProductWindow(productID);
            window.Owner = this;

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selected = ProductsGrid.SelectedItem as DataRowView;

            if (selected == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            int productID = Convert.ToInt32(selected["ProductID"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранный товар из каталога?",
                "Удаление товара",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(
                        "UPDATE Products SET IsActive = 0 WHERE ProductID = @ID",
                        connection))
                    {
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = productID;
                        command.ExecuteNonQuery();
                    }
                }

                LoadProducts();
                MessageBox.Show("Товар удалён из каталога.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message);
            }
        }

        private void ChangeOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow window = new OrdersWindow();
            window.Owner = this;
            window.ShowDialog();

            LoadOrders();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}


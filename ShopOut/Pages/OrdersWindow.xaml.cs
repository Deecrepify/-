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
    public partial class OrdersWindow : Window
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        public OrdersWindow()
        {
            InitializeComponent();

            if (SessionManager.Role != "Администратор")
            {
                MessageBox.Show("Доступ запрещён.");
                Close();
                return;
            }

            LoadOrders();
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

        private void OrdersGrid_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            DataRowView selected = OrdersGrid.SelectedItem as DataRowView;

            if (selected == null)
            {
                SelectedOrderTextBlock.Text = "Заказ не выбран";
                return;
            }

            SelectedOrderTextBlock.Text =
                "Выбран заказ №" + selected["OrderID"];

            string currentStatus = selected["Status"].ToString();

            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == currentStatus)
                {
                    StatusComboBox.SelectedItem = item;
                    return;
                }
            }

            StatusComboBox.SelectedIndex = 0;
        }

        private void SaveStatusButton_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selected = OrdersGrid.SelectedItem as DataRowView;

            if (selected == null)
            {
                MessageBox.Show("Сначала выберите заказ.");
                return;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус.");
                return;
            }

            int orderID = Convert.ToInt32(selected["OrderID"]);

            string status =
                ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "UPDATE Orders SET Status = @Status WHERE OrderID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Status", SqlDbType.NVarChar, 100).Value = status;
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = orderID;

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Заказ не найден.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Статус заказа успешно изменён.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса:\n" + ex.Message);
            }
        }
    }
}


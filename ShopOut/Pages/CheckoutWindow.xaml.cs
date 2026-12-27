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
using ShopOut.Mod;


namespace ShopOut.Pages
{
    public partial class CheckoutWindow : Window
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        public CheckoutWindow()
        {
            InitializeComponent();

            TotalTextBlock.Text =
                "Итого: " + CartManager.GetTotal().ToString("N0") + " ₽";
        }

        private void ConfirmOrderButton_Click(
            object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();

            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в аккаунт!");
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Заполните все данные доставки!");
                return;
            }

            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            foreach (CartItem item in CartManager.Items)
            {
                if (item.Quantity < 1)
                {
                    MessageBox.Show(
                        "Количество товара должно быть больше нуля!");
                    return;
                }

                if (item.VariantID <= 0)
                {
                    MessageBox.Show(
                        "У одного из товаров не указан вариант. Удалите его из корзины и добавьте заново.");
                    return;
                }
            }

            try
            {
                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                           connection.BeginTransaction())
                    {
                        try
                        {
                            // Создание заказа
                            string orderQuery = @"
                                INSERT INTO Orders
                                (UserID, OrderDate, TotalAmount, Status)
                                VALUES
                                (@UserID, GETDATE(), @TotalAmount, N'Новый');

                                SELECT SCOPE_IDENTITY();";

                            int orderId;

                            using (SqlCommand command =
                                   new SqlCommand(
                                       orderQuery,
                                       connection,
                                       transaction))
                            {
                                command.Parameters.Add(
                                    "@UserID",
                                    SqlDbType.Int).Value =
                                    SessionManager.UserID;

                                SqlParameter totalParameter =
                                    command.Parameters.Add(
                                        "@TotalAmount",
                                        SqlDbType.Decimal);

                                totalParameter.Precision = 18;
                                totalParameter.Scale = 2;
                                totalParameter.Value =
                                    CartManager.GetTotal();

                                orderId = Convert.ToInt32(
                                    command.ExecuteScalar());
                            }

                            // Добавление товаров и списание остатков
                            foreach (CartItem item in CartManager.Items)
                            {
                                string stockQuery = @"
                                    UPDATE ProductVariants
                                    SET StockQuantity = StockQuantity - @Quantity
                                    WHERE VariantID = @VariantID
                                      AND StockQuantity >= @Quantity;

                                    SELECT @@ROWCOUNT;";

                                using (SqlCommand command =
                                       new SqlCommand(
                                           stockQuery,
                                           connection,
                                           transaction))
                                {
                                    command.Parameters.Add(
                                        "@VariantID",
                                        SqlDbType.Int).Value =
                                        item.VariantID;

                                    command.Parameters.Add(
                                        "@Quantity",
                                        SqlDbType.Int).Value =
                                        item.Quantity;

                                    int updatedRows =
                                        Convert.ToInt32(
                                            command.ExecuteScalar());

                                    if (updatedRows != 1)
                                    {
                                        throw new Exception(
                                            "Недостаточно товара на складе: " +
                                            item.ProductName +
                                            "\nРазмер: " + item.SizeName +
                                            "\nЦвет: " + item.ColorName);
                                    }
                                }

                                // Сохранение позиции заказа
                                string itemQuery = @"
                                    INSERT INTO OrderItems
                                    (OrderID, VariantID, Quantity, UnitPrice)
                                    VALUES
                                    (@OrderID, @VariantID, @Quantity, @UnitPrice)";

                                using (SqlCommand command =
                                       new SqlCommand(
                                           itemQuery,
                                           connection,
                                           transaction))
                                {
                                    command.Parameters.Add(
                                        "@OrderID",
                                        SqlDbType.Int).Value =
                                        orderId;

                                    command.Parameters.Add(
                                        "@VariantID",
                                        SqlDbType.Int).Value =
                                        item.VariantID;

                                    command.Parameters.Add(
                                        "@Quantity",
                                        SqlDbType.Int).Value =
                                        item.Quantity;

                                    SqlParameter priceParameter =
                                        command.Parameters.Add(
                                            "@UnitPrice",
                                            SqlDbType.Decimal);

                                    priceParameter.Precision = 18;
                                    priceParameter.Scale = 2;
                                    priceParameter.Value = item.Price;

                                    command.ExecuteNonQuery();
                                }
                            }

                            // Подтверждение транзакции
                            transaction.Commit();

                            CartManager.Clear();

                            MessageBox.Show(
                                "Заказ №" + orderId +
                                " успешно оформлен!\n\n" +
                                "Получатель: " + fullName +
                                "\nТелефон: " + phone +
                                "\nАдрес: " + address,
                                "ShopOut",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                            Close();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка оформления заказа:\n" + ex.Message);
            }
        }
    }
}

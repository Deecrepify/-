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
using System.Globalization;

namespace ShopOut.Pages
{
    public partial class ProductWindow : Window
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        private readonly int? productID;

        public ProductWindow()
        {
            InitializeComponent();
            LoadCategories();
        }

        public ProductWindow(int id)
        {
            InitializeComponent();
            productID = id;

            TitleTextBlock.Text = "Редактирование товара";

            LoadCategories();
            LoadProduct();
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable table = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName",
                        connection))
                    {
                        adapter.Fill(table);
                    }

                    CategoryComboBox.ItemsSource = table.DefaultView;

                    if (table.Rows.Count > 0)
                        CategoryComboBox.SelectedIndex = 0;
                    else
                        MessageBox.Show("В базе данных нет категорий.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий:\n" + ex.Message);
            }
        }

        private void LoadProduct()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT ProductName, Description, Price,
                               CategoryID, ImagePath
                        FROM Products
                        WHERE ProductID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = productID.Value;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Товар не найден.");
                                Close();
                                return;
                            }

                            ProductNameTextBox.Text = reader["ProductName"].ToString();

                            DescriptionTextBox.Text =
                                reader["Description"] == DBNull.Value
                                ? "" : reader["Description"].ToString();

                            PriceTextBox.Text = Convert.ToDecimal(reader["Price"])
                                .ToString(CultureInfo.InvariantCulture);

                            ImagePathTextBox.Text =
                                reader["ImagePath"] == DBNull.Value
                                ? "" : reader["ImagePath"].ToString();

                            CategoryComboBox.SelectedValue =
                                Convert.ToInt32(reader["CategoryID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товара:\n" + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = ProductNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();
            string priceText = PriceTextBox.Text.Trim().Replace(',', '.');
            string imagePath = ImagePathTextBox.Text.Trim();

            decimal price;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название товара.");
                return;
            }

            if (!decimal.TryParse(priceText, NumberStyles.Any,
                CultureInfo.InvariantCulture, out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            if (CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query;

                    if (productID.HasValue)
                    {
                        query = @"
                            UPDATE Products
                            SET ProductName = @Name,
                                Description = @Description,
                                Price = @Price,
                                CategoryID = @CategoryID,
                                ImagePath = @ImagePath
                            WHERE ProductID = @ID";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO Products
                            (ProductName, Description, Price, CategoryID,
                             ImagePath, IsActive, CreatedAt)
                            VALUES
                            (@Name, @Description, @Price, @CategoryID,
                             @ImagePath, 1, GETDATE())";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;

                        command.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value =
                            string.IsNullOrWhiteSpace(description)
                            ? (object)DBNull.Value : description;

                        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
                        command.Parameters["@Price"].Precision = 18;
                        command.Parameters["@Price"].Scale = 2;

                        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
                            Convert.ToInt32(CategoryComboBox.SelectedValue);

                        command.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 500).Value =
                            string.IsNullOrWhiteSpace(imagePath)
                            ? (object)DBNull.Value : imagePath;

                        if (productID.HasValue)
                        {
                            command.Parameters.Add("@ID", SqlDbType.Int).Value =
                                productID.Value;
                        }

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Товар успешно сохранён.");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения товара:\n" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}


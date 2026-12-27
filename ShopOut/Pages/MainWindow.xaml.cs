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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using ShopOut.Help;
using ShopOut.Mod;
using System.IO;
using System.Collections.ObjectModel;

namespace ShopOut.Pages
{
    public class SizeOption
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class ColorOption
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class MainWindow : Window
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        private DataTable productsTable;

        public MainWindow()
        {
            InitializeComponent();

            UserTextBlock.Text =
                SessionManager.FullName + " (" + SessionManager.Role + ")";

            if (SessionManager.Role == "Администратор")
                AdminButton.Visibility = Visibility.Visible;

            SortComboBox.SelectedIndex = 0;

            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    DataTable categories = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName",
                        connection))
                    {
                        adapter.Fill(categories);
                    }

                    DataRow allRow = categories.NewRow();
                    allRow["CategoryID"] = 0;
                    allRow["CategoryName"] = "Все категории";
                    categories.Rows.InsertAt(allRow, 0);

                    CategoryComboBox.ItemsSource = categories.DefaultView;
                    CategoryComboBox.DisplayMemberPath = "CategoryName";
                    CategoryComboBox.SelectedValuePath = "CategoryID";
                    CategoryComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий:\n" + ex.Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT p.ProductID,
                               p.ProductName,
                               p.Description,
                               p.Price,
                               p.ImagePath,
                               p.CategoryID,
                               c.CategoryName
                        FROM Products p
                        LEFT JOIN Categories c
                            ON p.CategoryID = c.CategoryID
                        WHERE p.IsActive = 1
                        ORDER BY p.ProductID DESC";

                    productsTable = new DataTable();

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(productsTable);
                    }

                    productsTable.Columns.Add(
                        "ProductImage", typeof(ImageSource));

                    productsTable.Columns.Add(
                        "Sizes", typeof(ObservableCollection<SizeOption>));

                    productsTable.Columns.Add(
                        "Colors", typeof(ObservableCollection<ColorOption>));

                    productsTable.Columns.Add(
                        "SelectedSizeID", typeof(int));

                    productsTable.Columns.Add(
                        "SelectedColorID", typeof(int));

                    foreach (DataRow row in productsTable.Rows)
                    {
                        string imagePath =
                            row["ImagePath"] == DBNull.Value
                            ? ""
                            : row["ImagePath"].ToString();

                        row["ProductImage"] =
                            (object)LoadProductImage(imagePath) ?? DBNull.Value;
                    }

                    LoadProductVariants(connection);

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров:\n" + ex.Message);
            }
        }

        private void LoadProductVariants(SqlConnection connection)
        {
            string query = @"
                SELECT
                    pv.ProductID,
                    pv.VariantID,
                    pv.SizeID,
                    s.SizeName,
                    pv.ColorID,
                    c.ColorName,
                    pv.StockQuantity
                FROM ProductVariants pv
                INNER JOIN Sizes s ON pv.SizeID = s.SizeID
                INNER JOIN Colors c ON pv.ColorID = c.ColorID
                WHERE pv.StockQuantity > 0
                ORDER BY pv.ProductID, s.SizeName, c.ColorName";

            DataTable variants = new DataTable();

            using (SqlDataAdapter adapter =
                   new SqlDataAdapter(query, connection))
            {
                adapter.Fill(variants);
            }

            foreach (DataRow product in productsTable.Rows)
            {
                int productID = Convert.ToInt32(product["ProductID"]);

                var productVariants = variants.AsEnumerable()
                    .Where(v => Convert.ToInt32(v["ProductID"]) == productID)
                    .ToList();

                ObservableCollection<SizeOption> sizes =
                    new ObservableCollection<SizeOption>();

                ObservableCollection<ColorOption> colors =
                    new ObservableCollection<ColorOption>();

                foreach (DataRow variant in productVariants)
                {
                    int sizeID = Convert.ToInt32(variant["SizeID"]);
                    int colorID = Convert.ToInt32(variant["ColorID"]);

                    if (!sizes.Any(x => x.ID == sizeID))
                    {
                        sizes.Add(new SizeOption
                        {
                            ID = sizeID,
                            Name = variant["SizeName"].ToString()
                        });
                    }

                    if (!colors.Any(x => x.ID == colorID))
                    {
                        colors.Add(new ColorOption
                        {
                            ID = colorID,
                            Name = variant["ColorName"].ToString()
                        });
                    }
                }

                product["Sizes"] = sizes;
                product["Colors"] = colors;

                if (productVariants.Count > 0)
                {
                    product["SelectedSizeID"] =
                        Convert.ToInt32(productVariants[0]["SizeID"]);

                    product["SelectedColorID"] =
                        Convert.ToInt32(productVariants[0]["ColorID"]);
                }
                else
                {
                    product["SelectedSizeID"] = DBNull.Value;
                    product["SelectedColorID"] = DBNull.Value;
                }
            }
        }

        private ImageSource LoadProductImage(string imagePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imagePath))
                    return null;

                imagePath = imagePath.Trim();

                Uri imageUri;

                if (Uri.TryCreate(
                    imagePath, UriKind.Absolute, out Uri absoluteUri))
                {
                    if (absoluteUri.IsFile &&
                        !File.Exists(absoluteUri.LocalPath))
                        return null;

                    imageUri = absoluteUri;
                }
                else
                {
                    string fullPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        imagePath);

                    if (!File.Exists(fullPath))
                    {
                        fullPath = System.IO.Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Images",
                            imagePath);
                    }

                    if (!File.Exists(fullPath))
                        return null;

                    imageUri = new Uri(fullPath, UriKind.Absolute);
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = imageUri;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.DecodePixelWidth = 500;
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        private void ApplyFilters()
        {
            if (productsTable == null)
                return;

            string search = SearchTextBox.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]");

            int categoryID = 0;

            if (CategoryComboBox.SelectedValue != null)
            {
                int.TryParse(
                    CategoryComboBox.SelectedValue.ToString(),
                    out categoryID);
            }

            string filter = "ProductName LIKE '%" + search + "%'";

            if (categoryID > 0)
                filter += " AND CategoryID = " + categoryID;

            productsTable.DefaultView.RowFilter = filter;

            string sort = "ProductID DESC";

            if (SortComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string sortType = selectedItem.Tag.ToString();

                switch (sortType)
                {
                    case "PriceAsc":
                        sort = "Price ASC";
                        break;

                    case "PriceDesc":
                        sort = "Price DESC";
                        break;

                    case "NameAsc":
                        sort = "ProductName ASC";
                        break;

                    case "NameDesc":
                        sort = "ProductName DESC";
                        break;
                }
            }

            productsTable.DefaultView.Sort = sort;
            ProductsItemsControl.ItemsSource = productsTable.DefaultView;
        }

        private void SearchTextBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddToCart_Click(
            object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            DataRowView product = button.Tag as DataRowView;

            if (product == null)
                return;

            try
            {
                int productID =
                    Convert.ToInt32(product["ProductID"]);

                if (product["SelectedSizeID"] == DBNull.Value ||
                    product["SelectedColorID"] == DBNull.Value)
                {
                    MessageBox.Show(
                        "У этого товара сейчас нет доступных вариантов.",
                        "Нет в наличии",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                int sizeID =
                    Convert.ToInt32(product["SelectedSizeID"]);

                int colorID =
                    Convert.ToInt32(product["SelectedColorID"]);

                int variantID = 0;
                int stockQuantity = 0;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT TOP 1 VariantID, StockQuantity
                        FROM ProductVariants
                        WHERE ProductID = @ProductID
                          AND SizeID = @SizeID
                          AND ColorID = @ColorID";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ProductID", productID);

                        command.Parameters.AddWithValue(
                            "@SizeID", sizeID);

                        command.Parameters.AddWithValue(
                            "@ColorID", colorID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Такого сочетания размера и цвета нет в наличии.");
                                return;
                            }

                            variantID =
                                Convert.ToInt32(reader["VariantID"]);

                            stockQuantity =
                                Convert.ToInt32(reader["StockQuantity"]);
                        }
                    }
                }

                if (stockQuantity <= 0)
                {
                    MessageBox.Show("Выбранного варианта нет в наличии.");
                    return;
                }

                string sizeName =
                    product["Sizes"] is ObservableCollection<SizeOption> sizes
                    ? sizes.FirstOrDefault(x => x.ID == sizeID)?.Name
                    : "";

                string colorName =
                    product["Colors"] is ObservableCollection<ColorOption> colors
                    ? colors.FirstOrDefault(x => x.ID == colorID)?.Name
                    : "";

                CartItem item = new CartItem
                {
                    ProductID = productID,
                    VariantID = variantID,
                    ProductName = product["ProductName"].ToString(),
                    Price = Convert.ToDecimal(product["Price"]),
                    ImagePath = product["ImagePath"] == DBNull.Value
                        ? ""
                        : product["ImagePath"].ToString(),
                    SizeName = sizeName,
                    ColorName = colorName,
                    Quantity = 1
                };

                CartManager.Add(item);

                MessageBox.Show(
                    "Товар добавлен в корзину!",
                    "ShopOut",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить товар:\n" + ex.Message);
            }
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            CartWindow window = new CartWindow();
            window.ShowDialog();
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.Role != "Администратор")
            {
                MessageBox.Show("У вас нет доступа к администрированию.");
                return;
            }

            AdminWindow window = new AdminWindow();
            window.ShowDialog();

            LoadCategories();
            LoadProducts();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow window = new SettingsWindow();
            window.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите выйти из аккаунта?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            SessionManager.Logout();

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}

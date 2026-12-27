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
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Data;
using ShopOut.Help;

namespace ShopOut.Pages
{
    public partial class LoginWindow : Window
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните логин и пароль!");
                return;
            }

            try
            {
                byte[] passwordHash;

                using (SHA256 sha256 = SHA256.Create())
                {
                    passwordHash = sha256.ComputeHash(
                        Encoding.Unicode.GetBytes(password));
                }

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT u.UserID, u.Login, u.FullName, r.RoleName
                        FROM Users u
                        INNER JOIN Roles r ON u.RoleID = r.RoleID
                        WHERE u.Login = @Login
                        AND u.PasswordHash = @PasswordHash";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);

                        command.Parameters.Add(
                            "@PasswordHash",
                            SqlDbType.VarBinary,
                            32).Value = passwordHash;

                        using (SqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId =
                                    Convert.ToInt32(reader["UserID"]);

                                string userLogin =
                                    reader["Login"].ToString();

                                string fullName =
                                    reader["FullName"].ToString();

                                string role =
                                    reader["RoleName"].ToString();

                                // Сохраняем данные авторизованного пользователя
                                SessionManager.LoginUser(
                                    userId,
                                    userLogin,
                                    fullName,
                                    role);

                                MessageBox.Show(
                                    "Добро пожаловать, " + fullName + "!",
                                    "ShopOut",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                                MainWindow mainWindow = new MainWindow();
                                mainWindow.Show();

                                Close();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Неверный логин или пароль!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка подключения к базе данных:\n" + ex.Message);
            }
        }

        private void RegisterText_MouseLeftButtonUp(
            object sender, MouseButtonEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            Close();
        }
    }
}



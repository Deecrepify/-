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
using System.Security.Cryptography;

namespace ShopOut.Pages
{
    public partial class RegisterWindow : Window
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ClothingStore;Integrated Security=True;";

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string login = LoginTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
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

                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Login = @Login";

                    using (SqlCommand checkCommand =
                           new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.Add("@Login",
                            SqlDbType.NVarChar, 50).Value = login;

                        int count = Convert.ToInt32(
                            checkCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Такой логин уже существует!");
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO Users
                        (Login, PasswordHash, FullName, Email, Phone, RoleID)
                        VALUES
                        (@Login, @PasswordHash, @FullName, @Email, @Phone,
                         (SELECT RoleID FROM Roles WHERE RoleName = N'Пользователь'))";

                    using (SqlCommand command =
                           new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.Add("@Login",
                            SqlDbType.NVarChar, 50).Value = login;

                        command.Parameters.Add("@PasswordHash",
                            SqlDbType.VarBinary, 32).Value = passwordHash;

                        command.Parameters.Add("@FullName",
                            SqlDbType.NVarChar, 100).Value = fullName;

                        command.Parameters.Add("@Email",
                            SqlDbType.NVarChar, 100).Value = email;

                        command.Parameters.Add("@Phone",
                            SqlDbType.NVarChar, 20).Value = phone;

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Регистрация прошла успешно!");

                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка регистрации:\n" + ex.Message);
            }
        }

        private void LoginText_MouseLeftButtonUp(
            object sender, MouseButtonEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}


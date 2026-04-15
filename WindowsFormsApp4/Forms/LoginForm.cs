using System;
using System.Windows.Forms;
using Npgsql;
using ShoeStore.Models;

namespace ShoeStore.Forms
{
    public partial class LoginForm : Form
    {
        private const string ConnString =
            "Host=localhost;Port=5432;Database=testdb;Username=postgres;Password=Eugene0905;";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(ConnString))
                {
                    conn.Open();

                    const string sql = @"
                        SELECT u.UserID, u.FIO, r.RoleName
                        FROM Users u
                        JOIN Roles r ON u.RoleID = r.RoleID
                        WHERE u.Login = @login AND u.Password = @pass";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentUser.ID = reader.GetInt32(0);
                                CurrentUser.FIO = reader.GetString(1);
                                CurrentUser.Role = reader.GetString(2);
                                CurrentUser.Login = login;
                                CurrentUser.IsGuest = false;

                                MessageBox.Show(
                                    $"Добро пожаловать, {CurrentUser.FIO}!\nВаша роль: {CurrentUser.Role}",
                                    "Вход выполнен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                OpenCatalog();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ошибка подключения к базе данных.\nПроверьте настройки подключения.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser.Logout();
            CurrentUser.IsGuest = true;
            CurrentUser.Role = "Гость";
            OpenCatalog();
        }

        private void OpenCatalog()
        {
            var catalogForm = new CatalogForm();
            this.Hide();
            catalogForm.ShowDialog();
            this.Close();
        }
    }
}

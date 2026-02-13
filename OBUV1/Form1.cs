using OBUV1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace obuv
{
    public partial class  Form1: Form
    {
        // Строка подключения к вашей базе данных
        private readonly string _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ObUv1;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void entrance_Click_1(object sender, EventArgs e)
        {
            string login = loginBox.Text.Trim();
            string password = passBox.Text.Trim();

            if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(password))
            {
                var userRole = AuthenticateUser(login, password);
                switch (userRole)
                {
                    case "Администратор":
                        OpenAdminForm();   // Администратор → Form2
                        break;
                    case "Менеджер":
                        OpenManagerForm(); // Менеджер → Form3
                        break;
                    default:
                        OpenUserForm();    // Пользователь → Form4
                        break;
                }
            }
            else
            {
                ShowErrorMessage("Логин и пароль обязательны!");
            }
        }

        /// <summary>
        /// Проверка авторизации пользователя
        /// </summary>
        private string AuthenticateUser(string login, string password)
        {
            string role = null;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "SELECT Роль_сотрудника FROM Пользователь WHERE Логин=@login AND Пароль=@password";

                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        role = Convert.ToString(result).Trim(); // Просто Trim(), без ToLower()
                    }
                }
            }
            return role;
        }

        /// <summary>
        /// Переход на форму администратора (Form2)
        /// </summary>
        private void OpenAdminForm()
        {
            Hide();
            var form2 = new Form2();
            form2.Closed += (s, args) => Close(); // При закрытии Form2 закрывается и Form1
            form2.ShowDialog();
        }

        /// <summary>
        /// Переход на форму менеджера (Form3)
        /// </summary>
        private void OpenManagerForm()
        {
            Hide();
            var form3 = new Form3();
            form3.Closed += (s, args) => Close();
            form3.ShowDialog();
        }

        /// <summary>
        /// Переход на форму пользователя (Form4)
        /// </summary>
        private void OpenUserForm()
        {
            Hide();
            var form4 = new Form4();
            form4.Closed += (s, args) => Close();
            form4.ShowDialog();
        }

        /// <summary>
        /// Отображение сообщения об ошибке
        /// </summary>
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();  // создаём экземпляр Form4
            form4.Show();
            
        }
        }
    }


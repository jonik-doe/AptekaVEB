using AptekaVEB.Helpers;
using AptekaVEB.Models;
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

namespace AptekaVEB.AppData
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Аптека - Вход в систему";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();   // логин (email или телефон)
            string password = textBox2.Text;        // пароль

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин (Email или телефон)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            try
            {
                // Запрос для получения данных пользователя
                string query = @"
                    SELECT 
                        c.id_Client, 
                        c.First_name, 
                        c.Last_name, 
                        c.Birth_date, 
                        c.Phone, 
                        c.Email, 
                        c.Discount_percentage, 
                        c.Registration_date,
                        u.Role, 
                        u.PasswordHash
                    FROM Клиенты c
                    INNER JOIN Users u ON c.Email = u.Email
                    WHERE c.Email = @login OR c.Phone = @login";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@login", login)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                // Проверяем, найден ли пользователь
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("Пользователь с таким логином не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow row = result.Rows[0];
                string storedPassword = row["PasswordHash"].ToString();

                // Проверяем пароль
                if (storedPassword != password)
                {
                    MessageBox.Show("Неверный пароль!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Создаем объект пользователя и сохраняем в сессию
                SessionManager.CurrentUser = new User
                {
                    Id = Convert.ToInt32(row["id_Client"]),
                    Email = row["Email"].ToString(),
                    FirstName = row["First_name"].ToString(),
                    LastName = row["Last_name"].ToString(),
                    Phone = row["Phone"]?.ToString(),
                    Password = password,
                    Role = row["Role"].ToString(),
                    DiscountPercentage = Convert.ToDecimal(row["Discount_percentage"]),
                    RegistrationDate = Convert.ToDateTime(row["Registration_date"])
                };

                if (row["Birth_date"] != DBNull.Value)
                {
                    SessionManager.CurrentUser.BirthDate = Convert.ToDateTime(row["Birth_date"]);
                }

                // Сообщение об успешном входе
                MessageBox.Show($"Добро пожаловать, {SessionManager.CurrentUser.FirstName} {SessionManager.CurrentUser.LastName}!\n" +
                    $"Ваша роль: {SessionManager.CurrentUser.Role}\n" +
                    $"Ваша скидка: {SessionManager.CurrentUser.DiscountPercentage}%",
                    "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем главное окно
                Form3 mainForm = new Form3();
                mainForm.Show();

                // Скрываем текущее окно
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 registrationForm = new Form2();
            registrationForm.Show();
            this.Hide();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

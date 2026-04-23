using AptekaVEB.Helpers;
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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            txtPhone.KeyPress += textBox6_TextChanged;
            txtPhone.MaxLength = 18;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Аптека - Регистрация";
        }

        private bool ValidateForm()
        {
            // Проверка Email (логин)
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите Email!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (!textBox1.Text.Contains("@") || !textBox1.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный Email (например: user@mail.ru)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            // Проверка имени
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите имя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            if (textBox4.Text.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            // Проверка совпадения паролей
            if (textBox4.Text != textBox5.Text)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            return true;
        }

        // Проверка, существует ли пользователь с таким Email
        private bool IsEmailExists(string email)
        {
            string query = "SELECT COUNT(*) FROM Клиенты WHERE Email = @email";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@email", email)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(query, parameters));
            return count > 0;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            string email = textBox1.Text.Trim();

            if (IsEmailExists(email))
            {
                MessageBox.Show("Пользователь с таким Email уже существует!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Добавляем клиента
                string clientQuery = @"
                    INSERT INTO Клиенты (First_name, Last_name, Email, Phone, Registration_date)
                    VALUES (@firstName, @lastName, @email, @phone, GETDATE());
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] clientParams = new SqlParameter[]
                {
                    new SqlParameter("@firstName", textBox2.Text.Trim()),
                    new SqlParameter("@lastName", textBox3.Text.Trim()),
                    new SqlParameter("@email", email),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? "" : txtPhone.Text)
                };

                int clientId = Convert.ToInt32(DatabaseHelper.ExecuteScalar(clientQuery, clientParams));

                // Добавляем пользователя
                string userQuery = @"
                    INSERT INTO Users (ClientId, Email, PasswordHash, Role)
                    VALUES (@clientId, @email, @password, 'User')";

                SqlParameter[] userParams = new SqlParameter[]
                {
                    new SqlParameter("@clientId", clientId),
                    new SqlParameter("@email", email),
                    new SqlParameter("@password", textBox4.Text)
                };

                DatabaseHelper.ExecuteNonQuery(userQuery, userParams);

                MessageBox.Show("Регистрация успешно завершена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Возвращаемся на форму входа
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                if (!IsValidRussianPhone(txtPhone.Text))
                {
                    MessageBox.Show("Введите корректный российский номер телефона (11 цифр, начинается с 7 или 8)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // запрещаем ввод
            }

            // Ограничиваем длину 11 цифрами
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length >= 11 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {


        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }
       
        private bool IsValidRussianPhone(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            return digits.Length == 11 && (digits.StartsWith("7") || digits.StartsWith("8"));
        }
    }
}

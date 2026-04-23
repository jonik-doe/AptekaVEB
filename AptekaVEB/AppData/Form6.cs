using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AptekaVEB.Helpers;

namespace AptekaVEB.AppData
{
    public partial class Form6 : Form
    {
        private DataTable usersTable;

        public Form6()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Управление пользователями (только администратор)";
            this.WindowState = FormWindowState.Maximized;

            LoadUsers();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;

            dgvUsers.Columns.Clear();

            // Скрытая колонка ID клиента
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "id_Client";
            colId.DataPropertyName = "id_Client";
            colId.Visible = false;
            dgvUsers.Columns.Add(colId);

            // Имя
            DataGridViewTextBoxColumn colFirstName = new DataGridViewTextBoxColumn();
            colFirstName.Name = "First_name";
            colFirstName.HeaderText = "Имя";
            colFirstName.Width = 150;
            colFirstName.DataPropertyName = "First_name";
            dgvUsers.Columns.Add(colFirstName);

            // Фамилия
            DataGridViewTextBoxColumn colLastName = new DataGridViewTextBoxColumn();
            colLastName.Name = "Last_name";
            colLastName.HeaderText = "Фамилия";
            colLastName.Width = 150;
            colLastName.DataPropertyName = "Last_name";
            dgvUsers.Columns.Add(colLastName);

            // Email
            DataGridViewTextBoxColumn colEmail = new DataGridViewTextBoxColumn();
            colEmail.Name = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Width = 250;
            colEmail.DataPropertyName = "Email";
            dgvUsers.Columns.Add(colEmail);

            // Телефон
            DataGridViewTextBoxColumn colPhone = new DataGridViewTextBoxColumn();
            colPhone.Name = "Phone";
            colPhone.HeaderText = "Телефон";
            colPhone.Width = 150;
            colPhone.DataPropertyName = "Phone";
            dgvUsers.Columns.Add(colPhone);

            // Роль
            DataGridViewTextBoxColumn colRole = new DataGridViewTextBoxColumn();
            colRole.Name = "Role";
            colRole.HeaderText = "Роль";
            colRole.Width = 100;
            colRole.DataPropertyName = "Role";
            dgvUsers.Columns.Add(colRole);
        }

        private void LoadUsers()
        {
            string query = @"
                SELECT 
                    c.id_Client, 
                    c.First_name, 
                    c.Last_name, 
                    c.Email, 
                    c.Phone, 
                    u.Role
                FROM Клиенты c
                INNER JOIN Users u ON c.id_Client = u.ClientId
                ORDER BY c.id_Client";

            usersTable = DatabaseHelper.ExecuteQuery(query);
            dgvUsers.DataSource = usersTable;
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            string currentRole = dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString();
            string userName = dgvUsers.SelectedRows[0].Cells["First_name"].Value.ToString();

            // Нельзя менять роль самому себе
            if (clientId == SessionManager.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя изменить свою собственную роль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Определяем новую роль
            string newRole = "";
            if (currentRole == "User")
                newRole = "Manager";
            else if (currentRole == "Manager")
                newRole = "Admin";
            else if (currentRole == "Admin")
                newRole = "User";

            DialogResult result = MessageBox.Show(
                $"Пользователь: {userName}\n" +
                $"Текущая роль: {currentRole}\n" +
                $"Новая роль: {newRole}\n\n" +
                $"Изменить роль?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "UPDATE Users SET Role = @role WHERE ClientId = @id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@role", newRole),
                    new SqlParameter("@id", clientId)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                LoadUsers();
                MessageBox.Show($"Роль пользователя {userName} изменена на {newRole}!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            string userName = dgvUsers.SelectedRows[0].Cells["First_name"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Сбросить пароль пользователю {userName}?\n\n" +
                $"Новый пароль будет: 1234",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "UPDATE Users SET PasswordHash = '1234' WHERE ClientId = @id";
                DatabaseHelper.ExecuteNonQuery(query, new[] { new SqlParameter("@id", clientId) });

                MessageBox.Show($"Пароль пользователя {userName} сброшен на 1234!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("У вас нет прав на удаление пользователей!", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            string userName = dgvUsers.SelectedRows[0].Cells["First_name"].Value.ToString();
            string userRole = dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString();

            // Нельзя удалить самого себя
            if (clientId == SessionManager.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка, есть ли у пользователя заказы
            string checkOrdersQuery = "SELECT COUNT(*) FROM Продажи WHERE customer_id = @id";
            int ordersCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkOrdersQuery,
                new[] { new SqlParameter("@id", clientId) }));

            string warningMessage = $"Пользователь: {userName}\nРоль: {userRole}\n\n";

            if (ordersCount > 0)
            {
                warningMessage += $"⚠️ ВНИМАНИЕ! У пользователя есть {ordersCount} заказ(ов).\n" +
                                  "При удалении пользователя все его заказы также будут удалены!\n\n";
            }

            warningMessage += "Вы уверены, что хотите удалить этого пользователя?";

            DialogResult result = MessageBox.Show(warningMessage,
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Удаляем пользователя (каскадно удалятся заказы из-за FOREIGN KEY)
                    string deleteQuery = "DELETE FROM Клиенты WHERE id_Client = @id";
                    DatabaseHelper.ExecuteNonQuery(deleteQuery, new[] { new SqlParameter("@id", clientId) });

                    LoadUsers();
                    MessageBox.Show($"Пользователь {userName} успешно удалён!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChangeRole_Click_1(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }
            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            string currentRole = dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString();
            string newRole = currentRole == "User" ? "Manager" : (currentRole == "Manager" ? "Admin" : "User");
            if (MessageBox.Show($"Сменить роль с {currentRole} на {newRole}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE Users SET Role = @role WHERE ClientId = @id",
                    new[] { new SqlParameter("@role", newRole), new SqlParameter("@id", clientId) });
                LoadUsers();
                MessageBox.Show("Роль изменена!");
            }
        }

        private void btnDeleteUser_Click_1(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }
            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            string userName = dgvUsers.SelectedRows[0].Cells["First_name"].Value.ToString();
            if (clientId == SessionManager.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить себя!");
                return;
            }
            if (MessageBox.Show($"Удалить пользователя {userName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Клиенты WHERE id_Client = @id", new[] { new SqlParameter("@id", clientId) });
                LoadUsers();
                MessageBox.Show("Пользователь удалён!");
            }
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResetPassword_Click_1(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }
            int clientId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id_Client"].Value);
            if (MessageBox.Show("Сбросить пароль на 1234?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE Users SET PasswordHash = '1234' WHERE ClientId = @id",
                    new[] { new SqlParameter("@id", clientId) });
                MessageBox.Show("Пароль сброшен на 1234!");
            }
        }
    }
}
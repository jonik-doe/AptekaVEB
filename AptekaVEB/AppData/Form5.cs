using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AptekaVEB.Helpers;

namespace AptekaVEB.AppData
{
    public partial class Form5 : Form
    {
        private DataTable productsTable;
        private int currentProductId = 0;
        private bool isEditMode = false;

        public Form5()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Управление товарами";
            this.WindowState = FormWindowState.Maximized;

            LoadProducts();
            SetupDataGridView();
            SetButtonsState(false);
            ClearForm();
        }

        private void SetupDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.Columns.Clear();

            // Скрытая колонка ID
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "id_Medication";
            colId.DataPropertyName = "id_Medication";
            colId.Visible = false;
            dgvProducts.Columns.Add(colId);

            // Название
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "Name";
            colName.HeaderText = "Название";
            colName.Width = 250;
            colName.DataPropertyName = "Name";
            dgvProducts.Columns.Add(colName);

            // Форма
            DataGridViewTextBoxColumn colForm = new DataGridViewTextBoxColumn();
            colForm.Name = "Form";
            colForm.HeaderText = "Форма выпуска";
            colForm.Width = 150;
            colForm.DataPropertyName = "Form";
            dgvProducts.Columns.Add(colForm);

            // Дозировка
            DataGridViewTextBoxColumn colDosage = new DataGridViewTextBoxColumn();
            colDosage.Name = "Dosage";
            colDosage.HeaderText = "Дозировка";
            colDosage.Width = 120;
            colDosage.DataPropertyName = "Dosage";
            dgvProducts.Columns.Add(colDosage);

            // Цена
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "SellingPrice";
            colPrice.HeaderText = "Цена (₽)";
            colPrice.Width = 100;
            colPrice.DataPropertyName = "SellingPrice";
            colPrice.DefaultCellStyle = new DataGridViewCellStyle();
            colPrice.DefaultCellStyle.Format = "C2";
            dgvProducts.Columns.Add(colPrice);

            // Количество
            DataGridViewTextBoxColumn colQuantity = new DataGridViewTextBoxColumn();
            colQuantity.Name = "Quantity";
            colQuantity.HeaderText = "В наличии";
            colQuantity.Width = 100;
            colQuantity.DataPropertyName = "Quantity";
            dgvProducts.Columns.Add(colQuantity);

            // Рецепт
            DataGridViewCheckBoxColumn colRecept = new DataGridViewCheckBoxColumn();
            colRecept.Name = "Recept";
            colRecept.HeaderText = "По рецепту";
            colRecept.Width = 80;
            colRecept.DataPropertyName = "Recept";
            dgvProducts.Columns.Add(colRecept);
        }

        private void LoadProducts()
        {
            string query = @"
                SELECT 
                    m.id_Medication, 
                    m.Name, 
                    m.Form, 
                    m.Dosage, 
                    m.Recept,
                    ISNULL(s.quantity, 0) as Quantity,
                    ISNULL(s.selling_price, 0) as SellingPrice
                FROM Лекарства m
                LEFT JOIN Склад s ON m.id_Medication = s.medication_id
                ORDER BY m.Name";

            productsTable = DatabaseHelper.ExecuteQuery(query);
            dgvProducts.DataSource = productsTable;
        }

        private void SetButtonsState(bool editMode)
        {
            isEditMode = editMode;

            btnAdd.Enabled = !editMode;
            btnEdit.Enabled = !editMode && dgvProducts.SelectedRows.Count > 0;
            btnDelete.Enabled = !editMode && dgvProducts.SelectedRows.Count > 0 && SessionManager.CanDelete;
            btnSave.Enabled = editMode;
            btnCancel.Enabled = editMode;

            gbProductInfo.Enabled = editMode;
        }

        private void ClearForm()
        {
            currentProductId = 0;
            txtName.Text = "";
            txtForm.Text = "";
            txtDosage.Text = "";
            chkRecept.Checked = false;
            numPrice.Value = 0;
            numQuantity.Value = 0;
        }

        private void LoadProductToForm(DataRow row)
        {
            currentProductId = Convert.ToInt32(row["id_Medication"]);
            txtName.Text = row["Name"].ToString();
            txtForm.Text = row["Form"].ToString();
            txtDosage.Text = row["Dosage"].ToString();
            chkRecept.Checked = Convert.ToBoolean(row["Recept"]);
            numPrice.Value = Convert.ToDecimal(row["SellingPrice"]);
            numQuantity.Value = Convert.ToInt32(row["Quantity"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonsState(true);
            txtName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для редактирования!", "Информация");
                return;
            }

            DataRowView selected = (DataRowView)dgvProducts.SelectedRows[0].DataBoundItem;
            LoadProductToForm(selected.Row);
            SetButtonsState(true);
            txtName.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanDelete)
            {
                MessageBox.Show("У вас нет прав на удаление!", "Доступ запрещён");
                return;
            }

            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для удаления!", "Информация");
                return;
            }

            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id_Medication"].Value);

            // Проверка, есть ли товар в заказах
            string checkQuery = @"
                SELECT COUNT(*) 
                FROM Продажи_Товары st 
                JOIN Склад s ON st.stock_id = s.id 
                WHERE s.medication_id = @id";

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, new[] { new SqlParameter("@id", id) }));

            if (count > 0)
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах!",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM Лекарства WHERE id_Medication = @id",
                        new[] { new SqlParameter("@id", id) });

                    LoadProducts();
                    ClearForm();
                    SetButtonsState(false);
                    MessageBox.Show("Товар удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPrice.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        int medId = currentProductId;

                        if (medId == 0) // ДОБАВЛЕНИЕ
                        {
                            string insertMed = @"
                                INSERT INTO Лекарства (Name, Form, Dosage, Recept)
                                VALUES (@Name, @Form, @Dosage, @Recept);
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmd = new SqlCommand(insertMed, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@Form", string.IsNullOrWhiteSpace(txtForm.Text) ? DBNull.Value : (object)txtForm.Text);
                                cmd.Parameters.AddWithValue("@Dosage", string.IsNullOrWhiteSpace(txtDosage.Text) ? DBNull.Value : (object)txtDosage.Text);
                                cmd.Parameters.AddWithValue("@Recept", chkRecept.Checked);
                                medId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Добавляем на склад
                            string insertStock = @"
                                INSERT INTO Склад (medication_id, quantity, selling_price, expiry_date, batch_number, purchase_price, received_date)
                                VALUES (@medId, @qty, @price, DATEADD(YEAR, 2, GETDATE()), 'BATCH' + CAST(@medId AS VARCHAR), @price * 0.7, GETDATE())";

                            using (SqlCommand cmd = new SqlCommand(insertStock, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@medId", medId);
                                cmd.Parameters.AddWithValue("@qty", numQuantity.Value);
                                cmd.Parameters.AddWithValue("@price", numPrice.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else // РЕДАКТИРОВАНИЕ
                        {
                            string updateMed = @"
                                UPDATE Лекарства 
                                SET Name = @Name, Form = @Form, Dosage = @Dosage, Recept = @Recept
                                WHERE id_Medication = @Id";

                            using (SqlCommand cmd = new SqlCommand(updateMed, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@Form", string.IsNullOrWhiteSpace(txtForm.Text) ? DBNull.Value : (object)txtForm.Text);
                                cmd.Parameters.AddWithValue("@Dosage", string.IsNullOrWhiteSpace(txtDosage.Text) ? DBNull.Value : (object)txtDosage.Text);
                                cmd.Parameters.AddWithValue("@Recept", chkRecept.Checked);
                                cmd.Parameters.AddWithValue("@Id", medId);
                                cmd.ExecuteNonQuery();
                            }

                            // Обновляем склад
                            string updateStock = @"
                                UPDATE Склад 
                                SET quantity = @qty, selling_price = @price
                                WHERE medication_id = @medId";

                            using (SqlCommand cmd = new SqlCommand(updateStock, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@qty", numQuantity.Value);
                                cmd.Parameters.AddWithValue("@price", numPrice.Value);
                                cmd.Parameters.AddWithValue("@medId", medId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                }

                MessageBox.Show("Товар успешно сохранён!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProducts();
                ClearForm();
                SetButtonsState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonsState(false);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (!isEditMode && dgvProducts.SelectedRows.Count > 0)
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = SessionManager.CanDelete;
            }
            else if (dgvProducts.SelectedRows.Count == 0)
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonsState(true);
            txtName.Focus();
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }
            DataRowView selected = (DataRowView)dgvProducts.SelectedRows[0].DataBoundItem;
            LoadProductToForm(selected.Row);
            SetButtonsState(true);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (!SessionManager.CanDelete)
            {
                MessageBox.Show("Нет прав на удаление!");
                return;
            }
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }
            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id_Medication"].Value);
            string checkQuery = "SELECT COUNT(*) FROM Продажи_Товары st JOIN Склад s ON st.stock_id = s.id WHERE s.medication_id = @id";
            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, new[] { new SqlParameter("@id", id) }));
            if (count > 0)
            {
                MessageBox.Show("Нельзя удалить товар, он есть в заказах!");
                return;
            }
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Лекарства WHERE id_Medication = @id", new[] { new SqlParameter("@id", id) });
                LoadProducts();
                ClearForm();
                SetButtonsState(false);
                MessageBox.Show("Товар удалён!");
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }
            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0!");
                return;
            }
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    int medId = currentProductId;
                    if (medId == 0)
                    {
                        string insertMed = "INSERT INTO Лекарства (Name, Form, Dosage, Recept) VALUES (@Name, @Form, @Dos, @Rec); SELECT SCOPE_IDENTITY();";
                        using (SqlCommand cmd = new SqlCommand(insertMed, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Name", txtName.Text);
                            cmd.Parameters.AddWithValue("@Form", string.IsNullOrWhiteSpace(txtForm.Text) ? DBNull.Value : (object)txtForm.Text);
                            cmd.Parameters.AddWithValue("@Dos", string.IsNullOrWhiteSpace(txtDosage.Text) ? DBNull.Value : (object)txtDosage.Text);
                            cmd.Parameters.AddWithValue("@Rec", chkRecept.Checked);
                            medId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        string insertStock = "INSERT INTO Склад (medication_id, quantity, selling_price, expiry_date, batch_number, purchase_price, received_date) VALUES (@mid, @qty, @price, DATEADD(YEAR,2,GETDATE()), 'BATCH'+CAST(@mid AS VARCHAR), @price*0.7, GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(insertStock, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@mid", medId);
                            cmd.Parameters.AddWithValue("@qty", numQuantity.Value);
                            cmd.Parameters.AddWithValue("@price", numPrice.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateMed = "UPDATE Лекарства SET Name=@Name, Form=@Form, Dosage=@Dos, Recept=@Rec WHERE id_Medication=@Id";
                        using (SqlCommand cmd = new SqlCommand(updateMed, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Name", txtName.Text);
                            cmd.Parameters.AddWithValue("@Form", string.IsNullOrWhiteSpace(txtForm.Text) ? DBNull.Value : (object)txtForm.Text);
                            cmd.Parameters.AddWithValue("@Dos", string.IsNullOrWhiteSpace(txtDosage.Text) ? DBNull.Value : (object)txtDosage.Text);
                            cmd.Parameters.AddWithValue("@Rec", chkRecept.Checked);
                            cmd.Parameters.AddWithValue("@Id", medId);
                            cmd.ExecuteNonQuery();
                        }
                        string updateStock = "UPDATE Склад SET quantity=@qty, selling_price=@price WHERE medication_id=@mid";
                        using (SqlCommand cmd = new SqlCommand(updateStock, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@qty", numQuantity.Value);
                            cmd.Parameters.AddWithValue("@price", numPrice.Value);
                            cmd.Parameters.AddWithValue("@mid", medId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tran.Commit();
                }
            }
            MessageBox.Show("Сохранено!");
            LoadProducts();
            ClearForm();
            SetButtonsState(false);
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonsState(false);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
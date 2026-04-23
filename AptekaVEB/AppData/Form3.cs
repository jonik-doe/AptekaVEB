using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AptekaVEB.Helpers;
using AptekaVEB.Models;

namespace AptekaVEB.AppData
{
    public partial class Form3 : Form
    {
        private List<Product> products = new List<Product>();
        private DataTable categories;

        public Form3()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Аптека - Главное окно";
            this.WindowState = FormWindowState.Maximized;

            LoadCategories();
            LoadProducts();
            SetupDataGridView();
            UpdateUIByRole();
            UpdateUserInfo();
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

            // Колонка "Название"
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "Name";
            colName.HeaderText = "Название";
            colName.Width = 250;
            colName.DataPropertyName = "Name";
            dgvProducts.Columns.Add(colName);

            // Колонка "Форма выпуска"
            DataGridViewTextBoxColumn colForm = new DataGridViewTextBoxColumn();
            colForm.Name = "Form";
            colForm.HeaderText = "Форма";
            colForm.Width = 100;
            colForm.DataPropertyName = "Form";
            dgvProducts.Columns.Add(colForm);

            // Колонка "Дозировка"
            DataGridViewTextBoxColumn colDosage = new DataGridViewTextBoxColumn();
            colDosage.Name = "Dosage";
            colDosage.HeaderText = "Дозировка";
            colDosage.Width = 100;
            colDosage.DataPropertyName = "Dosage";
            dgvProducts.Columns.Add(colDosage);

            // Колонка "Цена"
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "Price";
            colPrice.HeaderText = "Цена";
            colPrice.Width = 100;
            colPrice.DataPropertyName = "SellingPrice";
            colPrice.DefaultCellStyle = new DataGridViewCellStyle();
            colPrice.DefaultCellStyle.Format = "C2";
            dgvProducts.Columns.Add(colPrice);

            // Колонка "В наличии"
            DataGridViewTextBoxColumn colQuantity = new DataGridViewTextBoxColumn();
            colQuantity.Name = "Quantity";
            colQuantity.HeaderText = "В наличии";
            colQuantity.Width = 80;
            colQuantity.DataPropertyName = "Quantity";
            dgvProducts.Columns.Add(colQuantity);

            // Колонка "По рецепту"
            DataGridViewCheckBoxColumn colRecept = new DataGridViewCheckBoxColumn();
            colRecept.Name = "NeedPrescription";
            colRecept.HeaderText = "По рецепту";
            colRecept.Width = 80;
            colRecept.DataPropertyName = "NeedPrescription";
            dgvProducts.Columns.Add(colRecept);

            // Подсветка дорогих товаров
            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
        }

        // Подсветка товаров дороже 1000 рублей
        private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvProducts.Columns["Price"].Index)
            {
                if (e.RowIndex < products.Count)
                {
                    var product = products[e.RowIndex];
                    if (product.SellingPrice > 1000)
                    {
                        dgvProducts.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                        dgvProducts.Rows[e.RowIndex].DefaultCellStyle.Font =
                            new Font(dgvProducts.DefaultCellStyle.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT id_Сategori, Name FROM Категории ORDER BY Name";
                categories = DatabaseHelper.ExecuteQuery(query);

                // Создаем временную таблицу с добавленным пунктом "Все категории"
                DataTable dtWithAll = new DataTable();
                dtWithAll.Columns.Add("id_Сategori", typeof(int));
                dtWithAll.Columns.Add("Name", typeof(string));

                // Добавляем пункт "Все категории" (id = 0)
                dtWithAll.Rows.Add(0, "Все категории");

                // Добавляем остальные категории
                foreach (DataRow row in categories.Rows)
                {
                    dtWithAll.Rows.Add(row["id_Сategori"], row["Name"]);
                }

                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "id_Сategori";
                cmbCategory.DataSource = dtWithAll;
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadProducts()
        {
            try
            {
                string query = @"
                    SELECT 
                        m.id_Medication, 
                        m.Name, 
                        m.Form, 
                        m.Dosage, 
                        m.Recept,
                        m.ImagePath,
                        c.Name as CategoryName, 
                        mn.Name as ManufacturerName,
                        s.id as StockId,
                        s.quantity, 
                        s.selling_price, 
                        s.expiry_date
                    FROM Лекарства m
                    LEFT JOIN Категории c ON m.id_Category = c.id_Сategori
                    LEFT JOIN Производители mn ON m.id_Manufactur = mn.id_Manufactur
                    LEFT JOIN Склад s ON m.id_Medication = s.medication_id
                    WHERE s.quantity > 0 AND s.expiry_date > GETDATE()";

                var parameters = new List<SqlParameter>();

                // Поиск по названию
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    query += " AND m.Name LIKE @search";
                    parameters.Add(new SqlParameter("@search", "%" + txtSearch.Text.Trim() + "%"));
                }

                // Фильтр по категории
                if (cmbCategory.SelectedIndex > 0) // 0 - это "Все категории"
                {
                    int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                    query += " AND m.id_Category = @catId";
                    parameters.Add(new SqlParameter("@catId", categoryId));
                }

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());

                products.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    Product product = new Product();
                    product.Id = Convert.ToInt32(row["id_Medication"]);
                    product.Name = row["Name"].ToString();
                    product.Form = row["Form"]?.ToString();
                    product.Dosage = row["Dosage"]?.ToString();
                    product.NeedPrescription = Convert.ToBoolean(row["Recept"]);
                    product.ImagePath = row["ImagePath"]?.ToString();
                    product.CategoryName = row["CategoryName"]?.ToString();
                    product.ManufacturerName = row["ManufacturerName"]?.ToString();
                    product.StockId = Convert.ToInt32(row["StockId"]);
                    product.Quantity = Convert.ToInt32(row["quantity"]);
                    product.SellingPrice = Convert.ToDecimal(row["selling_price"]);
                    product.ExpiryDate = Convert.ToDateTime(row["expiry_date"]);
                    products.Add(product);
                }

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;

                lblProductsCount.Text = $"Найдено товаров: {products.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateUserInfo()
        {
            if (SessionManager.CurrentUser != null)
            {
                lblUserInfo.Text = $"👤 {SessionManager.CurrentUser.FirstName} {SessionManager.CurrentUser.LastName}\n" +
                                   $"⭐ Роль: {SessionManager.CurrentUser.Role}\n" +
                                   $"💳 Скидка: {SessionManager.CurrentUser.DiscountPercentage}%";
            }
        }


        private void UpdateUIByRole()
        {
            // Кнопки для менеджера и админа
            btnManageProducts.Visible = SessionManager.IsManager;
            btnManageUsers.Visible = SessionManager.IsAdmin;
            btnReports.Visible = SessionManager.IsManager;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для добавления в корзину!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Product selectedProduct = (Product)dgvProducts.SelectedRows[0].DataBoundItem;

            // Проверка на рецепт
            if (selectedProduct.NeedPrescription)
            {
                DialogResult result = MessageBox.Show("Этот товар отпускается по рецепту. У вас есть рецепт?",
                    "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;
            }

            // Проверка наличия
            if (selectedProduct.Quantity <= 0)
            {
                MessageBox.Show("Товара нет в наличии!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ДОБАВЛЯЕМ ТОВАР В КОРЗИНУ (без открытия окна)
            CartManager.AddToCart(selectedProduct, 1);

            MessageBox.Show($"{selectedProduct.Name} добавлен в корзину!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      
        // КНОПКА "ВЫЙТИ"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.CurrentUser = null;
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
        

        private void lblUserInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                int selectedCategoryId = 0;

                // Получаем ID выбранной категории (если выбрана не "Все категории")
                if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedValue != null)
                {
                    selectedCategoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                }

                string query = @"
            SELECT 
                m.id_Medication, 
                m.Name, 
                m.Form, 
                m.Dosage, 
                m.Recept,
                m.ImagePath,
                c.Name as CategoryName, 
                mn.Name as ManufacturerName,
                s.id as StockId,
                s.quantity, 
                s.selling_price, 
                s.expiry_date
            FROM Лекарства m
            LEFT JOIN Категории c ON m.id_Category = c.id_Сategori
            LEFT JOIN Производители mn ON m.id_Manufactur = mn.id_Manufactur
            LEFT JOIN Склад s ON m.id_Medication = s.medication_id
            WHERE s.quantity > 0 AND s.expiry_date > GETDATE()";

                var parameters = new System.Collections.Generic.List<SqlParameter>();

                // Поиск по названию
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += " AND m.Name LIKE @search";
                    parameters.Add(new SqlParameter("@search", "%" + searchText + "%"));
                }

                // Фильтр по категории
                if (selectedCategoryId > 0)
                {
                    query += " AND m.id_Category = @catId";
                    parameters.Add(new SqlParameter("@catId", selectedCategoryId));
                }

                query += " ORDER BY m.Name";

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());

                products.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    Product product = new Product();
                    product.Id = Convert.ToInt32(row["id_Medication"]);
                    product.Name = row["Name"].ToString();
                    product.Form = row["Form"]?.ToString();
                    product.Dosage = row["Dosage"]?.ToString();
                    product.NeedPrescription = Convert.ToBoolean(row["Recept"]);
                    product.ImagePath = row["ImagePath"]?.ToString();
                    product.CategoryName = row["CategoryName"]?.ToString();
                    product.ManufacturerName = row["ManufacturerName"]?.ToString();
                    product.StockId = Convert.ToInt32(row["StockId"]);
                    product.Quantity = Convert.ToInt32(row["quantity"]);
                    product.SellingPrice = Convert.ToDecimal(row["selling_price"]);
                    product.ExpiryDate = Convert.ToDateTime(row["expiry_date"]);
                    products.Add(product);
                }

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;

                if (products.Count == 0)
                {
                    MessageBox.Show("Товары не найдены!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsManager)  // Менеджер или Админ
            {
                Form5 manageProductsForm = new Form5();
                manageProductsForm.ShowDialog();
                LoadProducts(); // Обновляем каталог после изменений
            }
            else
            {
                MessageBox.Show("У вас нет прав доступа к управлению товарами!",
                    "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsAdmin)
            {
                Form6 usersForm = new Form6();
                usersForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("У вас нет прав доступа к управлению пользователями!",
                    "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsManager)  // Менеджер или Админ
            {
                Form7 reportsForm = new Form7();
                reportsForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("У вас нет прав доступа к отчетам!",
                    "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
          
        }

        private void btnViewCart_Click_1(object sender, EventArgs e)
        {
            Form4 cartForm = new Form4();
            cartForm.ShowDialog();

            // После закрытия корзины обновляем список товаров (на случай, если количество изменилось)
            LoadProducts();
        }

        private void lblProductsCount_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

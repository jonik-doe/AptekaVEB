using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AptekaVEB.Helpers;

namespace AptekaVEB.AppData
{
    public partial class Form7 : Form
    {
        private DataTable reportTable;

        public Form7()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Отчёты о продажах";
            this.WindowState = FormWindowState.Maximized;

            // Устанавливаем даты по умолчанию
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); // начало месяца
            dtpTo.Value = DateTime.Now; // сегодня

            SetupDataGridView();
            LoadReport();
        }

        private void SetupDataGridView()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;

            dgvReport.Columns.Clear();

            // Дата продажи
            DataGridViewTextBoxColumn colDate = new DataGridViewTextBoxColumn();
            colDate.Name = "sale_date";
            colDate.HeaderText = "Дата";
            colDate.Width = 120;
            colDate.DataPropertyName = "sale_date";
            colDate.DefaultCellStyle = new DataGridViewCellStyle();
            colDate.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvReport.Columns.Add(colDate);

            // Покупатель
            DataGridViewTextBoxColumn colCustomer = new DataGridViewTextBoxColumn();
            colCustomer.Name = "customer";
            colCustomer.HeaderText = "Покупатель";
            colCustomer.Width = 200;
            colCustomer.DataPropertyName = "customer";
            dgvReport.Columns.Add(colCustomer);

            // Email покупателя
            DataGridViewTextBoxColumn colEmail = new DataGridViewTextBoxColumn();
            colEmail.Name = "email";
            colEmail.HeaderText = "Email";
            colEmail.Width = 200;
            colEmail.DataPropertyName = "email";
            dgvReport.Columns.Add(colEmail);

            // Товар
            DataGridViewTextBoxColumn colProduct = new DataGridViewTextBoxColumn();
            colProduct.Name = "product";
            colProduct.HeaderText = "Товар";
            colProduct.Width = 200;
            colProduct.DataPropertyName = "product";
            dgvReport.Columns.Add(colProduct);

            // Категория
            DataGridViewTextBoxColumn colCategory = new DataGridViewTextBoxColumn();
            colCategory.Name = "category";
            colCategory.HeaderText = "Категория";
            colCategory.Width = 150;
            colCategory.DataPropertyName = "category";
            dgvReport.Columns.Add(colCategory);

            // Количество
            DataGridViewTextBoxColumn colQuantity = new DataGridViewTextBoxColumn();
            colQuantity.Name = "quantity";
            colQuantity.HeaderText = "Кол-во";
            colQuantity.Width = 80;
            colQuantity.DataPropertyName = "quantity";
            dgvReport.Columns.Add(colQuantity);

            // Цена
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "price";
            colPrice.HeaderText = "Цена";
            colPrice.Width = 100;
            colPrice.DataPropertyName = "price";
            colPrice.DefaultCellStyle = new DataGridViewCellStyle();
            colPrice.DefaultCellStyle.Format = "C2";
            dgvReport.Columns.Add(colPrice);

            // Сумма
            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.Name = "total";
            colTotal.HeaderText = "Сумма";
            colTotal.Width = 120;
            colTotal.DataPropertyName = "total";
            colTotal.DefaultCellStyle = new DataGridViewCellStyle();
            colTotal.DefaultCellStyle.Format = "C2";
            dgvReport.Columns.Add(colTotal);
        }

        private void LoadReport()
        {
            try
            {
                string query = @"
                    SELECT 
                        s.sale_date,
                        c.First_name + ' ' + c.Last_name AS customer,
                        c.Email AS email,
                        m.Name AS product,
                        cat.Name AS category,
                        si.quantity,
                        si.price,
                        si.quantity * si.price AS total
                    FROM Продажи s
                    INNER JOIN Клиенты c ON s.customer_id = c.id_Client
                    INNER JOIN Продажи_Товары si ON s.id = si.sale_id
                    INNER JOIN Склад st ON si.stock_id = st.id
                    INNER JOIN Лекарства m ON st.medication_id = m.id_Medication
                    LEFT JOIN Категории cat ON m.id_Category = cat.id_Сategori
                    WHERE s.sale_date BETWEEN @from AND @to";

                var parameters = new System.Collections.Generic.List<SqlParameter>();
                parameters.Add(new SqlParameter("@from", dtpFrom.Value.Date));
                parameters.Add(new SqlParameter("@to", dtpTo.Value.Date.AddDays(1).AddSeconds(-1)));

                // Фильтр по рецептурным товарам
                if (chkOnlyPrescription.Checked)
                {
                    query += " AND m.Recept = 1";
                }

                query += " ORDER BY s.sale_date DESC";

                reportTable = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
                dgvReport.DataSource = reportTable;

                // Подсчёт общей выручки
                decimal totalSum = 0;
                foreach (DataRow row in reportTable.Rows)
                {
                    totalSum += Convert.ToDecimal(row["total"]);
                }

                lblTotal.Text = $"💰 ОБЩАЯ ВЫРУЧКА: {totalSum:C2}";

                // Информация о количестве записей
                if (reportTable.Rows.Count == 0)
                {
                    lblTotal.Text += $"  |  Записей: 0";
                    MessageBox.Show("За выбранный период продаж не найдено!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblTotal.Text += $"  |  Количество продаж: {reportTable.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчёта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Дата 'с' не может быть больше даты 'по'!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReport();
        }

        // Кнопка "ТОП-10 ТОВАРОВ" (опционально)
        private void btnTopProducts_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        m.Name AS product,
                        SUM(si.quantity) AS total_quantity,
                        SUM(si.quantity * si.price) AS total_amount,
                        COUNT(DISTINCT s.id) AS sale_count
                    FROM Продажи s
                    INNER JOIN Продажи_Товары si ON s.id = si.sale_id
                    INNER JOIN Склад st ON si.stock_id = st.id
                    INNER JOIN Лекарства m ON st.medication_id = m.id_Medication
                    WHERE s.sale_date BETWEEN @from AND @to
                    GROUP BY m.Name
                    ORDER BY total_amount DESC";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@from", dtpFrom.Value.Date),
                    new SqlParameter("@to", dtpTo.Value.Date.AddDays(1).AddSeconds(-1))
                };

                DataTable topProducts = DatabaseHelper.ExecuteQuery(query, parameters);

                // Показываем в отдельном окне
                Form topForm = new Form();
                topForm.Text = "Топ-10 товаров по продажам";
                topForm.Size = new System.Drawing.Size(600, 400);
                topForm.StartPosition = FormStartPosition.CenterScreen;

                DataGridView dgvTop = new DataGridView();
                dgvTop.Dock = DockStyle.Fill;
                dgvTop.AutoGenerateColumns = true;
                dgvTop.DataSource = topProducts;
                dgvTop.ReadOnly = true;

                // Переименовываем колонки
                if (dgvTop.Columns["product"] != null)
                    dgvTop.Columns["product"].HeaderText = "Товар";
                if (dgvTop.Columns["total_quantity"] != null)
                    dgvTop.Columns["total_quantity"].HeaderText = "Кол-во продано";
                if (dgvTop.Columns["total_amount"] != null)
                {
                    dgvTop.Columns["total_amount"].HeaderText = "На сумму";
                    dgvTop.Columns["total_amount"].DefaultCellStyle.Format = "C2";
                }
                if (dgvTop.Columns["sale_count"] != null)
                    dgvTop.Columns["sale_count"].HeaderText = "Кол-во покупок";

                topForm.Controls.Add(dgvTop);
                topForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShow_Click_1(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Дата 'с' не может быть больше даты 'по'!");
                return;
            }
            LoadReport();
        }
    }
}
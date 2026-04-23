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
    public partial class Form4 : Form
    {
       
        public Form4(Product product = null)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Аптека - Корзина";
            this.MinimumSize = new Size(600, 400);

            SetupDataGridView();
            UpdateUserInfo();
            LoadCart();
        }


        private void SetupDataGridView()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;

            dgvCart.Columns.Clear();

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "ProductName";
            colName.HeaderText = "Товар";
            colName.Width = 250;
            colName.DataPropertyName = "Product.Name";
            dgvCart.Columns.Add(colName);

            DataGridViewTextBoxColumn colForm = new DataGridViewTextBoxColumn();
            colForm.Name = "Form";
            colForm.HeaderText = "Форма";
            colForm.Width = 100;
            colForm.DataPropertyName = "Product.Form";
            dgvCart.Columns.Add(colForm);

            DataGridViewTextBoxColumn colDosage = new DataGridViewTextBoxColumn();
            colDosage.Name = "Dosage";
            colDosage.HeaderText = "Дозировка";
            colDosage.Width = 100;
            colDosage.DataPropertyName = "Product.Dosage";
            dgvCart.Columns.Add(colDosage);

            DataGridViewTextBoxColumn colQuantity = new DataGridViewTextBoxColumn();
            colQuantity.Name = "Quantity";
            colQuantity.HeaderText = "Кол-во";
            colQuantity.Width = 80;
            colQuantity.DataPropertyName = "Quantity";
            dgvCart.Columns.Add(colQuantity);

            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "Price";
            colPrice.HeaderText = "Цена";
            colPrice.Width = 100;
            colPrice.DataPropertyName = "Product.SellingPrice";
            colPrice.DefaultCellStyle = new DataGridViewCellStyle();
            colPrice.DefaultCellStyle.Format = "C2";
            dgvCart.Columns.Add(colPrice);

            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.Name = "Total";
            colTotal.HeaderText = "Сумма";
            colTotal.Width = 100;
            colTotal.DataPropertyName = "TotalPrice";
            colTotal.DefaultCellStyle = new DataGridViewCellStyle();
            colTotal.DefaultCellStyle.Format = "C2";
            dgvCart.Columns.Add(colTotal);
        }
        private void UpdateUserInfo()
        {
            if (SessionManager.CurrentUser != null)
            {
                lblUserInfo.Text = $"👤 {SessionManager.CurrentUser.FirstName} {SessionManager.CurrentUser.LastName}\n" +
                                   $"💳 Скидка: {SessionManager.CurrentUser.DiscountPercentage}%";
            }
        }
        // Загрузка корзины в таблицу
        private void LoadCart()
        {
            var cartItems = CartManager.GetCartItems();
            dgvCart.DataSource = null;
            dgvCart.DataSource = cartItems;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subtotal = CartManager.GetSubtotal();
            decimal discountPercent = SessionManager.CurrentUser?.DiscountPercentage ?? 0;
            decimal discountAmount = subtotal * (discountPercent / 100);
            decimal total = subtotal - discountAmount;

            lblSubtotal.Text = $"💰 Товаров на сумму: {subtotal:C2}";
            lblDiscount.Text = $"🎁 Скидка ({discountPercent}%): {discountAmount:C2}";
            lblTotal.Text = $"💳 К оплате: {total:C2}";

            btnCheckout.Enabled = (CartManager.GetCartItems().Count > 0);
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CartItem selected = (CartItem)dgvCart.SelectedRows[0].DataBoundItem;

            // Проверка: не превышает ли запрашиваемое количество остаток на складе
            if (selected.Quantity >= selected.Product.Quantity)
            {
                MessageBox.Show($"На складе только {selected.Product.Quantity} шт. этого товара!",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selected.Quantity++;
            LoadCart(); // обновить отображение и итоги
        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            var cartItems = CartManager.GetCartItems();
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = CartManager.GetSubtotal();
            decimal discountPercent = SessionManager.CurrentUser?.DiscountPercentage ?? 0;
            decimal discountAmount = subtotal * (discountPercent / 100);
            decimal total = subtotal - discountAmount;

            DialogResult result = MessageBox.Show(
                $"📋 ИНФОРМАЦИЯ О ЗАКАЗЕ:\n\n" +
                $"Товаров: {cartItems.Sum(c => c.Quantity)} шт.\n" +
                $"Сумма: {subtotal:C2}\n" +
                $"Скидка ({discountPercent}%): {discountAmount:C2}\n" +
                $"К оплате: {total:C2}\n\nОформить заказ?",
                "Подтверждение заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        string saleQuery = @"
                            INSERT INTO Продажи (customer_id, sale_date, total_amount)
                            VALUES (@customerId, GETDATE(), @total);
                            SELECT SCOPE_IDENTITY();";

                        int saleId;
                        using (SqlCommand cmd = new SqlCommand(saleQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@customerId", SessionManager.CurrentUser.Id);
                            cmd.Parameters.AddWithValue("@total", total);
                            saleId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var item in cartItems)
                        {
                            string itemQuery = @"
                                INSERT INTO Продажи_Товары (sale_id, stock_id, quantity, price)
                                VALUES (@saleId, @stockId, @quantity, @price)";

                            using (SqlCommand cmd = new SqlCommand(itemQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@saleId", saleId);
                                cmd.Parameters.AddWithValue("@stockId", item.Product.StockId);
                                cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.Product.SellingPrice);
                                cmd.ExecuteNonQuery();
                            }

                            string updateStockQuery = "UPDATE Склад SET quantity = quantity - @qty WHERE id = @stockId";
                            using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@stockId", item.Product.StockId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show($"✅ ЗАКАЗ УСПЕШНО ОФОРМЛЕН!\nСумма к оплате: {total:C2}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CartManager.ClearCart();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    
 

        private void lblCartTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblUserInfo_Click(object sender, EventArgs e)
        {

        }

        private void lblDiscount_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

       
        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            CartItem selected = (CartItem)dgvCart.SelectedRows[0].DataBoundItem;

            if (selected.Quantity > 1)
            {
                selected.Quantity--;
                LoadCart();
            }
            else
            {
                DialogResult result = MessageBox.Show($"Удалить {selected.Product.Name} из корзины?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    CartManager.RemoveFromCart(selected);
                    LoadCart();
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            CartItem selected = (CartItem)dgvCart.SelectedRows[0].DataBoundItem;

            DialogResult result = MessageBox.Show($"Удалить {selected.Product.Name} из корзины?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                CartManager.RemoveFromCart(selected);
                LoadCart();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (CartManager.GetCartItems().Count == 0) return;

            DialogResult result = MessageBox.Show("Очистить всю корзину?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                CartManager.ClearCart();
                LoadCart();
            }
        }
        

       
    }
}

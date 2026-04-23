namespace AptekaVEB.Models
{
    public class CartItem
    {
        // Товар
        public Product Product { get; set; }

        // Количество
        public int Quantity { get; set; }

        // Общая стоимость этой позиции
        public decimal TotalPrice
        {
            get
            {
                decimal price = Product.DiscountPercent.HasValue
                    ? Product.FinalPrice
                    : Product.SellingPrice;
                return price * Quantity;
            }
        }

        // Конструктор по умолчанию
        public CartItem()
        {
            Product = new Product();
            Quantity = 1;
        }

        // Конструктор с параметрами
        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }
    }
}
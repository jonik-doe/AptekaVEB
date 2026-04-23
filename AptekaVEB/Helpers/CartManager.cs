using System.Collections.Generic;
using System.Linq;
using AptekaVEB.Models;

namespace AptekaVEB.Helpers
{
    public static class CartManager
    {
        // Статический список – общая корзина для всего приложения
        private static List<CartItem> _cart = new List<CartItem>();

        // Получить все товары в корзине
        public static List<CartItem> GetCartItems()
        {
            return _cart.ToList();
        }

        // Добавить товар (или увеличить количество)
        public static void AddToCart(Product product, int quantity = 1)
        {
            var existing = _cart.FirstOrDefault(c => c.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _cart.Add(new CartItem { Product = product, Quantity = quantity });
            }
        }

        // Удалить одну позицию
        public static void RemoveFromCart(CartItem item)
        {
            _cart.Remove(item);
        }

        // Уменьшить количество (если станет 0 – удалить)
        public static void DecreaseQuantity(CartItem item)
        {
            if (item.Quantity > 1)
                item.Quantity--;
            else
                _cart.Remove(item);
        }

        // Очистить всю корзину
        public static void ClearCart()
        {
            _cart.Clear();
        }

        // Получить общую сумму без скидки
        public static decimal GetSubtotal()
        {
            return _cart.Sum(c => c.Product.SellingPrice * c.Quantity);
        }

        // Получить сумму со скидкой пользователя
        public static decimal GetTotalWithDiscount(decimal discountPercent)
        {
            decimal subtotal = GetSubtotal();
            decimal discount = subtotal * (discountPercent / 100);
            return subtotal - discount;
        }
    }
}
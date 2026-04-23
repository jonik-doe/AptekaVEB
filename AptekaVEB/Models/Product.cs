using System;

namespace AptekaVEB.Models
{
    public class Product
    {
        // ID лекарства
        public int Id { get; set; }

        // Название
        public string Name { get; set; }

        // ID категории
        public int? CategoryId { get; set; }

        // Название категории (для отображения)
        public string CategoryName { get; set; }

        // ID производителя
        public int? ManufacturerId { get; set; }

        // Название производителя (для отображения)
        public string ManufacturerName { get; set; }

        // Форма выпуска (таблетки, сироп, мазь и т.д.)
        public string Form { get; set; }

        // Дозировка
        public string Dosage { get; set; }

        // Нужен ли рецепт
        public bool NeedPrescription { get; set; }

        // Описание
        public string Description { get; set; }

        // Путь к изображению
        public string ImagePath { get; set; }

        // ID записи на складе
        public int StockId { get; set; }

        // Количество в наличии
        public int Quantity { get; set; }

        // Закупочная цена
        public decimal PurchasePrice { get; set; }

        // Цена продажи
        public decimal SellingPrice { get; set; }

        // Старая цена (для акций)
        public decimal? OldPrice { get; set; }

        // Процент скидки
        public decimal? DiscountPercent { get; set; }

        // Срок годности
        public DateTime ExpiryDate { get; set; }

        // Финальная цена с учетом скидки
        public decimal FinalPrice
        {
            get
            {
                if (DiscountPercent.HasValue)
                {
                    return SellingPrice * (1 - DiscountPercent.Value / 100);
                }
                return SellingPrice;
            }
        }

        // Проверка на просрочку
        public bool IsExpired
        {
            get { return ExpiryDate < DateTime.Now; }
        }

        // Проверка на наличие
        public bool IsInStock
        {
            get { return Quantity > 0 && !IsExpired; }
        }
    }
}
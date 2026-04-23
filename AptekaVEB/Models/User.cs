using System;

namespace AptekaVEB.Models
{
    public class User
    {
        // ID клиента из таблицы Клиенты
        public int Id { get; set; }

        // Email (логин)
        public string Email { get; set; }

        // Пароль (в открытом виде, без хэширования)
        public string Password { get; set; }

        // Имя
        public string FirstName { get; set; }

        // Фамилия
        public string LastName { get; set; }

        // Телефон
        public string Phone { get; set; }

        // Дата рождения
        public DateTime? BirthDate { get; set; }

        // Роль: User, Manager, Admin
        public string Role { get; set; }

        // Дата регистрации
        public DateTime RegistrationDate { get; set; }

        // Процент скидки
        public decimal DiscountPercentage { get; set; }

        // Полное имя (для отображения)
        public string FullName
        {
            get { return $"{FirstName} {LastName}"; }
        }
    }
}
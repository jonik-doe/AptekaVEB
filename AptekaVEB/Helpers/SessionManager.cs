using AptekaVEB.Models;

namespace AptekaVEB.Helpers
{
    public static class SessionManager
    {
        // Текущий авторизованный пользователь (хранится пока приложение открыто)
        public static User CurrentUser { get; set; }

        // Проверка: авторизован ли пользователь
        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        // Проверка: является ли пользователь администратором
        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role == "Admin"; }
        }

        // Проверка: является ли пользователь менеджером (или админом)
        public static bool IsManager
        {
            get { return CurrentUser != null && (CurrentUser.Role == "Manager" || CurrentUser.Role == "Admin"); }
        }

        // Проверка: может ли пользователь удалять записи (только админ)
        public static bool CanDelete
        {
            get { return IsAdmin; }
        }

        // Проверка: может ли пользователь редактировать (менеджер или админ)
        public static bool CanEdit
        {
            get { return IsManager; }
        }
    }
}
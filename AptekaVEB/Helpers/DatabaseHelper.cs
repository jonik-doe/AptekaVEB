using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AptekaVEB.Helpers
{
    public static class DatabaseHelper
    {
        // Получаем строку подключения из файла App.config
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["AptekaDB"].ConnectionString;
            }
        }

        // Создает новое подключение к базе данных
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Выполняет SELECT запрос и возвращает таблицу с результатами
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable resultTable = new DataTable();

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Добавляем параметры, если они есть
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        connection.Open();
                        adapter.Fill(resultTable);
                    }
                }
            }

            return resultTable;
        }

        // Выполняет INSERT, UPDATE, DELETE запросы
        // Возвращает количество затронутых строк
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected;

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // Выполняет запрос и возвращает одно значение (например, COUNT, SCOPE_IDENTITY)
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result;

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    result = command.ExecuteScalar();
                }
            }

            return result;
        }
    }
}
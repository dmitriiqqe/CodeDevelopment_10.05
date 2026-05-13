using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace ProgramInterface
{
    public static class DbManager
    {
        // Твоя проверенная строка подключения
        private static string connString = "server=localhost;user=root;password=48976627;database=mydb;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }

        // Метод для получения данных (для таблиц и ComboBox)
        public static DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable table = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при получении данных: " + ex.Message);
            }
            return table;
        }

        // Метод для выполнения команд (Добавление, Удаление, Обновление)
        public static int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении операции: " + ex.Message);
                return -1;
            }
        }
    }
}
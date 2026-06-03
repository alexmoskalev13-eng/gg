using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace ToyStoreApp
{
    public static class DbHelper
    {
        // ВАША ПРАВИЛЬНАЯ СТРОКА ПОДКЛЮЧЕНИЯ
        private static string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=demo;Trusted_Connection=True;";
        public static List<dynamic> Query(string sql, object parameters = null)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var result = connection.Query(sql, parameters);
                return result.AsList();
            }
        }

        public static dynamic QueryFirst(string sql, object parameters = null)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                return connection.QueryFirstOrDefault(sql, parameters);
            }
        }

        public static int Execute(string sql, object parameters = null)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                return connection.Execute(sql, parameters);
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
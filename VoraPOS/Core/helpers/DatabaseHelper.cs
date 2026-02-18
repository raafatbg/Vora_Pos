using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Linq;

namespace VoraPOS.Core.helpers
{
    public static class DatabaseHelper
    {
        // Your specific connection string for Vora_stage1
        private static string connectionString = @"Server=DESKTOP-TVOR3BK;Database=Vora_stage1;Trusted_Connection=True;TrustServerCertificate=True;";

        public static IDbConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static List<T> LoadData<T>(string sql)
        {
            using (IDbConnection cnn = GetConnection())
            {
                return cnn.Query<T>(sql).ToList();
            }
        }

        public static void ExecuteRaw(string sql, object parameters)
        {
            using (IDbConnection cnn = GetConnection())
            {
                cnn.Execute(sql, parameters);
            }
        }
    }
}
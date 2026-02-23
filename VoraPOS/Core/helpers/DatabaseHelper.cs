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
        private static string connectionString = @"Server=DESKTOP-TVOR3BK;Database=Vora_stage1;Trusted_Connection=True;TrustServerCertificate=True;";

        public static IDbConnection GetConnection() => new SqlConnection(connectionString);

        // FIX: Use 'object?' instead of 'var'. 
        // The '?' means it can be null, and '= null' makes it optional.
        public static List<T> LoadData<T>(string sql, object? parameters = null)
        {
            using (IDbConnection cnn = GetConnection())
            {
                // We MUST pass 'parameters' to Dapper's Query method here
                return cnn.Query<T>(sql, parameters).ToList();
            }
        }

        public static void Execute(string sql, object? parameters = null)
        {
            using (IDbConnection cnn = GetConnection())
            {
                cnn.Execute(sql, parameters);
            }
        }

        public static T ExecuteScalar<T>(string sql, object? parameters = null)
        {
            using (IDbConnection cnn = GetConnection())
            {
#pragma warning disable CS8603 
                return cnn.ExecuteScalar<T>(sql, parameters);
#pragma warning restore CS8603 
            }
        }
    }
}
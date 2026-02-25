using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Text;
using Dapper;

namespace ISE
{
    internal class TransactionRepository
    {
        public static void AddTransaction(TransactionModel transaction)
        {
            using IDbConnection conn = new SqliteConnection(DB.GetConnectionString());
            string sql = @"INSERT INTO Transactions 
                           (Category, Amount, Date) 
                           VALUES (@Category, @Amount, @Date)";
            conn.Execute(sql, transaction);
        }
        public static List<TransactionModel> GetTransactions(Category category)
        {
            using IDbConnection conn = new SqliteConnection(DB.GetConnectionString());
            string sql = @"SELECT *  
                           FROM Transactions
                           WHERE Category = @Category";
            var output = conn.Query<TransactionModel>(sql, new { Category = category.ToString() });
            return [.. output];
        }
    }
}

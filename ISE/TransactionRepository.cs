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
                           (Category, EntryType, Amount, Date) 
                           VALUES (@Category, @EntryType, @Amount, @Date)";
            conn.Execute(sql, new { Category = transaction.Category.ToString(),EntryType = transaction.EntryType.ToString(), Amount = transaction.Amount, Date = transaction.Date });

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

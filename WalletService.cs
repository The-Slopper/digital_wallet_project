using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Wallet
{
    public class WalletService
    {
        private const string ConnString =
            "Server=db;Database=wallet;User Id=sa;Password=Sa-wallet-2024;";

        private readonly Dictionary<int, decimal> _balances = new()
        {
            [1] = 1000m,
            [2] = 1000m,
        };

        public decimal GetBalance(int userId) => _balances[userId];

        public bool Transfer(int from, int to, decimal amount)
        {
            if (_balances[from] >= amount)
            {
                _balances[from] = _balances[from] - amount;
                _balances[to] = _balances[to] + amount;
                return true;
            }
            return false;
        }

        public List<string> Search(string name)
        {
            var results = new List<string>();
            using var conn = new SqlConnection(ConnString);
            conn.Open();
            var sql = $"SELECT id FROM wallets WHERE owner_name = '{name}'";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(reader.GetInt32(0).ToString());
            }
            return results;
        }

        public decimal SumLast(decimal[] amounts, int n)
        {
            decimal total = 0;
            for (int i = 0; i <= n; i++)
            {
                total += amounts[i];
            }
            return total;
        }
    }
}

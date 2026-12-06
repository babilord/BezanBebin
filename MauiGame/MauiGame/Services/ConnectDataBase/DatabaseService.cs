// مسیر: MauiGame/Services/ConnectDataBase/DatabaseService.cs
using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;           // پکیج Microsoft.Data.SqlClient را حتما اضافه کن
using MauiGame.Models;
using System.Runtime.CompilerServices;

namespace MauiGame.Services.ConnectDataBase
{
    /// <summary>
    /// پیاده‌سازی IDatabaseService با استفاده از ADO.NET و SqlClient
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        readonly string _connectionString;

        /// <summary>
        /// کانستراکتور: کانکشن‌استرینگ از DI به اینجا تزریق می‌شود
        /// </summary>
        public DatabaseService(string connectionString)
            => _connectionString = connectionString;

        /// <inheritdoc/>
        public async Task<StageContent?> GetStageContentAsync(int playerId)
        {
            const string sql = @"
SELECT 
    p.FirstName, p.LastName, p.PlayerID, p.Stage,
    p.UserName, p.PlayerName,
    l.Puzzle1, l.Puzzle2, l.Picture1, l.Picture2, l.Answer
FROM dbo.Player p
LEFT JOIN dbo.Levels l
    ON p.Stage = l.GameStage
WHERE p.PlayerID = @playerId;
";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add(new SqlParameter("@playerId", SqlDbType.Int)
            {
                Value = playerId
            });

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            // خواندن ردیف و نگاشت به مدل
            var content = new StageContent
            {
               
               
               // Stage = Convert.ToInt32(reader["Stage"]),     // ← اینجا از Convert استفاده کن
               // PlayerName = reader.GetString(reader.GetOrdinal("PlayerName"))


                PlayerID = Convert.ToInt32(reader["PlayerID"]),  // یا GetInt32 اگر مطمئنی INT است
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                PlayerName = reader.GetString(reader.GetOrdinal("PlayerName")),
                Stage = Convert.ToInt32(reader["Stage"]),     // ← اینجا از Convert استفاده کن

                GameStage = reader.GetInt32(reader.GetOrdinal("GameStage")),
                Puzzle1 = reader.GetString(reader.GetOrdinal("Puzzle1")),
                Puzzle2 = reader.GetString(reader.GetOrdinal("Puzzle2")),

                Picture1 = reader.IsDBNull(reader.GetOrdinal("Picture1"))
                                ? Array.Empty<byte>()
                                : (byte[])reader["Picture1"],

                Picture2 = reader.IsDBNull(reader.GetOrdinal("Picture2"))
                                ? Array.Empty<byte>()
                                : (byte[])reader["Picture2"],

                Answer = reader.GetString(reader.GetOrdinal("Answer"))
            };

            return content;
        }

        // Update
        public async Task UpdateStageAsync(int playerId, int newStage)
        {
            const string sql = "UPDATE dbo.Player SET Stage = @newStage WHERE PlayerID = @playerId";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@newStage", newStage);
            cmd.Parameters.AddWithValue("@playerId", playerId);
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task UpdateCoin(int playerId, int newCoin)
        {
            const string sql = "UPDATE dbo.Player SET Coin = @newCoin WHERE PlayerID = @playerId";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@newCoin", newCoin);
            cmd.Parameters.AddWithValue("@playerId", playerId);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int?> GetPlayerStageAsync(int playerId)
        {
            const string sql = @"
SELECT Stage
  FROM dbo.Player
 WHERE PlayerID = @playerId;
";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add(new SqlParameter("@playerId", SqlDbType.Int)
            {
                Value = playerId
            });

            var result = await cmd.ExecuteScalarAsync();
            if (result == null || result == DBNull.Value)
                return null;

            return Convert.ToInt32(result);
        }

        public async Task<int?> GetCoinAsync(int playerId)
        {
            const string sql = @"
SELECT Coin
  FROM dbo.Player
 WHERE PlayerID = @playerId;
";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add(new SqlParameter("@playerId", SqlDbType.Int)
            {
                Value = playerId
            });

            var result = await cmd.ExecuteScalarAsync();
            if (result == null || result == DBNull.Value)
                return null;

            return Convert.ToInt32(result);
        }

        public async Task<User?> GetUserByCredentialsAsync(string username, string password)
        {
            const string sql = @"
SELECT 
    PlayerID, UserName, Stage, PlayerName, Coin
  FROM dbo.Player 
 WHERE UserName = @username
   AND Password = @password;
";
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add(new SqlParameter("@username", SqlDbType.NVarChar, 100) { Value = username });
            cmd.Parameters.Add(new SqlParameter("@password", SqlDbType.NVarChar, 100) { Value = password });

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new User
            {
                PlayerID = Convert.ToInt32(reader["PlayerID"]),  // یا GetInt32 اگر مطمئنی INT است
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                Stage = Convert.ToInt32(reader["Stage"]),     // ← اینجا از Convert استفاده کن
                PlayerName = reader.GetString(reader.GetOrdinal("PlayerName")),
                Coin = Convert.ToInt32(reader["Coin"]),     // ← اینجا از Convert استفاده کن
            };
        }
    }
}

using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class BaseSqliteService<T> where T : new()
    {
        private readonly SQLiteAsyncConnection _database;

        public BaseSqliteService(string dbName)
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, dbName);
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<T>().Wait(); // ساخت جدول برای مدل داده
        }

        public BaseSqliteService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "bbGame.db");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<T>().Wait(); // ساخت جدول برای مدل داده
        }

        public Task<List<T>> GetAllAsync()
        {
            return _database.Table<T>().ToListAsync();
        }

        public Task<T?> GetByIdAsync(object pk)
        {
            return _database.FindAsync<T>(pk);
        }

        public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return _database.Table<T>().Where(predicate).ToListAsync();
        }

        public Task<int> AddAsync(T item)
        {
            return _database.InsertAsync(item);
        }

        public Task<int> AddRengeAsync(List<T> items)
        {
            return _database.InsertAllAsync(items);
        }

        public Task<int> UpdateAsync(T item)
        {
            return _database.UpdateAsync(item);
        }

        public Task<int> DeleteAsync(T item)
        {
            return _database.DeleteAsync(item);
        }

        public Task<int> ClearAsync()
        {
            return _database.DeleteAllAsync<T>();
        }
    }
}

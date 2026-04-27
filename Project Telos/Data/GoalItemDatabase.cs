using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Telos.Models;
namespace Project_Telos.Data
{
    public class GoalItemDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public GoalItemDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<GoalEntryItem>().Wait();
        }

        public Task<List<GoalEntryItem>> GetAllAsync()
        {
            return _database.Table<GoalEntryItem>().ToListAsync();
        }

        public Task<int> SaveAsync(GoalEntryItem item)
        {
            if (item.Id != 0)
            {
                return _database.UpdateAsync(item);
            }
            else
            {
                return _database.InsertAsync(item);
            }
        }

        public Task<int> DeleteAsync(GoalEntryItem item)
        {
            return _database.DeleteAsync(item);
        }

        public Task<int> CountAsync()
        {
          return _database.Table<GoalEntryItem>().CountAsync();
        }
    }


}

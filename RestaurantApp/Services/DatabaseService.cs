using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using RestaurantApp.Models;

namespace RestaurantApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private async Task Init()
        {
            if (_database != null)
                return;
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "restaurants.db");

            _database = new SQLiteAsyncConnection(databasePath);
            await _database.CreateTableAsync<Restaurant>();
        }

        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            await Init();
            return await _database.Table<Restaurant>().ToListAsync();
        }

        public async Task AddRestaurantAsync(Restaurant restaurant)
        {
            await Init();
            await _database.InsertAsync(restaurant);
        }
        public async Task UpdateRestaurantAsync(Restaurant restaurant)
        {
            await Init();
            await _database.UpdateAsync(restaurant);
        }
        public async Task DeleteRestaurantAsync(Restaurant restaurant)
        {
            await Init();
            await _database.DeleteAsync(restaurant);
        }
    }
}

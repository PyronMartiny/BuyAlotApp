using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BuyAlotApp.Models;

namespace Buyalot.Data
{
    public class Database
    {
        readonly SQLiteAsyncConnection _db;

        public Database(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<User>().Wait(); // Create user table
            _db.CreateTableAsync<Product>().Wait(); // Create product table
            _db.CreateTableAsync<CartItem>().Wait(); // Create cart table
        }

        public Task<User?> GetUserByEmailAsync(string email) =>
            _db.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();

        public Task<int> AddUserAsync(User user) => _db.InsertAsync(user);

        public async Task<User?> AuthenticateUserAsync(string email, string password) // Check login credentials
        {
            return await _db.Table<User>()
                .Where(u => u.Email == email && u.Password == password)
                .FirstOrDefaultAsync();
        }

        public Task<int> AddProductAsync(Product product) => _db.InsertAsync(product);
        public Task<List<Product>> GetProductsAsync() => _db.Table<Product>().ToListAsync();
        public Task<int> DeleteProductAsync(Product product) => _db.DeleteAsync(product);

        public Task<int> AddToCartAsync(CartItem item) => _db.InsertAsync(item);
        public Task<List<CartItem>> GetCartItemsAsync() => _db.Table<CartItem>().ToListAsync();
        public Task<int> RemoveFromCartAsync(CartItem item) => _db.DeleteAsync(item);
        public Task<int> ClearCartAsync() => _db.DeleteAllAsync<CartItem>();
    }
}


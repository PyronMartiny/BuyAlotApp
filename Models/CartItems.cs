using SQLite;

namespace BuyAlotApp.Models
{
    public class CartItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Kept for compatibility with existing code that references Price
        public decimal Price { get; set; }

        // New: readable product name stored with cart item
        [SQLite.MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        // New: unit price for the cart item
        public decimal UnitPrice { get; set; }
    }
}
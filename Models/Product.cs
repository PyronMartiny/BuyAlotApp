using SQLite;
namespace BuyAlotApp.Models
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(50)]
        public string ProductId { get; set; } = string.Empty;

        [SQLite.MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [SQLite.MaxLength(100)]
        public string Type { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}

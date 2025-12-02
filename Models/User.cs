using SQLite;

namespace BuyAlotApp.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [SQLite.MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Unique, SQLite.MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        [SQLite.MaxLength(20)]
        public string MobileNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
    }
}

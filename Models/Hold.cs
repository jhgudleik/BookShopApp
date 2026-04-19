using System;

namespace BookShopApp.Models
{
    public class Hold
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string CustomerName { get; set; }
        public int Quantity { get; set; }
        public DateTime HoldDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

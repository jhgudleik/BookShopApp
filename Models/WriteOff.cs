using System;

namespace BookShopApp.Models
{
    public class WriteOff
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
        public DateTime WriteOffDate { get; set; }
    }
}

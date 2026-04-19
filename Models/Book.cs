using System.ComponentModel.DataAnnotations;

namespace BookShopApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; }
        [Required] public string Author { get; set; }
        [Required] public string Publisher { get; set; }
        [Required] public int Pages { get; set; }
        [Required] public string Genre { get; set; }
        [Required] public int Year { get; set; }
        [Required] public decimal CostPrice { get; set; }
        [Required] public decimal SalePrice { get; set; }
        [Required] public int Quantity { get; set; }
    }
}

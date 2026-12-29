using System.ComponentModel.DataAnnotations;
namespace ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product title is required.")]
        public string Title { get; set; }
        public string Description { get; set; }

        [Required(ErrorMessage = "Product category is required.")]
        public string Category { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }

        [Required]
        [Url]
        public string Thumbnail { get; set; }
    }
}

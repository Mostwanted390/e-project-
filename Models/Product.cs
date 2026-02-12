using System.ComponentModel.DataAnnotations;

namespace JavaFlorist.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Occasion { get; set; }

        // Yeh image ka path store karega (e.g., /images/rose.jpg)
        public string ImageUrl { get; set; }
    }
}
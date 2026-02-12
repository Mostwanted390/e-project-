using System.ComponentModel.DataAnnotations;

namespace java_florist.Models
{
    public class Bouquet_Model
    {
    }
}
public class Bouquet
{
    [Key]
    public int BouquetId { get; set; }

    [Required]
    public string? Name { get; set; }

    public decimal Price { get; set; }

    public string? Occasion { get; set; } // Birthday, Wedding, etc.
    public string? ImageUrl { get; set; } // Image dikhane ke liye
}
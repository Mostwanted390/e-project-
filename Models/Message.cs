using System.ComponentModel.DataAnnotations;

namespace java_florist.Models
{
    public class Message_Model
    {
    }
}
public class Message
{
    [Key]
    public int OccasionId { get; set; } // Occasion ka ID ya Name

    public string? OccasionName { get; set; } // e.g., "Birthday"

    public string? Messages { get; set; } // Predefined message
}
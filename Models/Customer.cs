using System.ComponentModel.DataAnnotations;

namespace java_florist.Models
{
    public class Customer_Model
    {
    }
}
public class Customer
{
    [Key]
    public int CustId { get; set; } // Unique ID

    [Required]
    public string? F_Name { get; set; }

    public string? L_Name { get; set; }

    public DateTime Dob { get; set; }

    public string? Gender { get; set; }

    [Required]
    public long P_No { get; set; }

    public string? Address { get; set; }

    // Login ke liye yeh fields add honge (Requirements mein nahi diya par zaroori hain)
    public string? Email { get; set; }
    public string? Password { get; set; }
}
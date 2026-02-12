using System.ComponentModel.DataAnnotations;

namespace java_florist.Models
{
    public class Delivery_Model
    {
    }
}
public class Order
{
    [Key]
    public int OrderId { get; set; }

    // Customer jisne order kiya
    public int CustId { get; set; }
    public Customer? Customer { get; set; }

    // Delivery Details (Jise bhejna hai)
    public string? RecipientName { get; set; }
    public string? RecipientAddress { get; set; }
    public long RecipientPhone { get; set; }

    public DateTime DeliveryDate { get; set; }

    public string? Message { get; set; } // Custom or Selected message

    public decimal TotalAmount { get; set; }

    public string? PaymentStatus { get; set; } // "Paid"

    // Order Items (Ek order mein multiple bouquets ho sakte hain)
    public List<OrderItem>? OrderItems { get; set; }
}

public class OrderItem
{
    public int OrderItemId { get; set; }
    public int BouquetId { get; set; }
    public Bouquet? Bouquet { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
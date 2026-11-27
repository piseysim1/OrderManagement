
namespace OrderService.Models;

public class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now; 
    public bool Active { get; set; } = true;

    public ICollection<OrderItem> Items { get; set; } = [];
}

public  record OrderCreatedEvent( 
    Guid EventId, 
    int OrderId, 
    string CustomerName, 
    decimal TotalAmount,
    DateTime CreatedAt
);
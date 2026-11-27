using OrderService.Models;

namespace OrderService.Types;

public class OrderAdd
{
    public string CustomerName { get; set; } = string.Empty;

    public List<OrderItemAdd> Items { get; set; } = [];
}

public class OrderItemAdd
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

public class EditOrder : Order
{

}
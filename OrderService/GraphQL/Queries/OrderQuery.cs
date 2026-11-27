
using OrderService.Extensions;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.GraphQL.Queries;

public class OrderQuery
{
    public Task<List<Order>> GetOrders([Service] Services.OrdersService orderService)
    {
        return orderService.GetAllAsync();
    }

    public Task<ApiResponse<Order?>> GetOrderById(int id,[Service] OrdersService orderService)
    {
        return orderService.GetByIdAsync(id);
    }
}


using OrderService.Extensions;
using OrderService.Models;
using OrderService.Services;
using OrderService.Types;

namespace OrderService.GraphQL.Mutations;

public class OrderMutation
{
    public Task<ApiResponse<Order>> CreateOrder( OrderAdd input, [Service] OrdersService orderService)
    {
        return orderService.CreateOrderAsync(input);
    }
    public Task<ApiResponse<Order>> EditOrder (EditOrder model, [Service] OrdersService orderService)
    {
        return orderService.EditOrderAsync(model);
    }
}

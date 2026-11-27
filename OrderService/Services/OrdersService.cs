using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OrderService.Extensions;
using OrderService.Models;
using OrderService.Publishers;
using OrderService.Types;
namespace OrderService.Services;
public class OrdersService (OrderDbContext _db , IMapper _mapper, ILogger<OrdersService> _logger)
{
    private readonly IOrderEventPublisher _orderEventPublisher;
    public async Task<List<Order>> GetAllAsync()
    {
        var orders = await  _db.Orders.Include(o => o.Items).Where(o => o.Active).ToListAsync();
        _logger.LogInformation("Retrieved {OrderCount} active orders.", orders.Count);
        return orders;
    }

    public async Task<ApiResponse<Order>> GetByIdAsync(int id)
    {
        var order= await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id && o.Active);
        if (order is null)
        {
            _logger.LogWarning("Order with Id {OrderId} was not found.", id);
            return ApiResponse<Order>.ErrorResponse(Messages.OrderNotFound(id), statusCode: 404);
            
        }
       
        _logger.LogInformation("Retrieved Order Id: {OrderId}", id);
        return ApiResponse<Order>.Ok(order, Messages.Success, statusCode: 200);
    }
    
    public async Task<ApiResponse<Order>> CreateOrderAsync(OrderAdd model)
    {
        if (model.Items is null || model.Items.Count == 0)
        {
            _logger.LogWarning("CreateOrder failed for {Customer}: empty items.", model.CustomerName);
            return ApiResponse<Order>.ErrorResponse(Messages.EmptyOrderItems, statusCode: 400);
        }

        var order = _mapper.Map<Order>(model);
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var orderEvent = new OrderCreatedEvent(
            EventId: Guid.NewGuid(),
            OrderId: order.Id,
            CustomerName: order.CustomerName,
            TotalAmount: order.TotalAmount,
            CreatedAt: DateTime.Now
        );

        await _orderEventPublisher.PublishOrderCreatedAsync(orderEvent);

        _logger.LogInformation("Created order {OrderId} with total {Total}.", order.Id, order.TotalAmount);
        return ApiResponse<Order>.Ok(order, Messages.OrderCreated, statusCode: 201);
    }
    public async Task<ApiResponse<Order>> EditOrderAsync(EditOrder model)
    {
        if (model == null || model.Id <= 0)
        {
            return ApiResponse<Order>.ErrorResponse("Order Id is required.", statusCode: 400);
        }

        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == model.Id && o.Active);

        if (order == null)
        {
            return ApiResponse<Order>.ErrorResponse(Messages.EmptyOrderItems, statusCode: 404);
        }

        _mapper.Map(model, order);

        await _db.SaveChangesAsync();
        return ApiResponse<Order>.Ok(order, Messages.OrderUpdated, statusCode: 200);
    }

}

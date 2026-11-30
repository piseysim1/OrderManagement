using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OrderService.Extensions;
using OrderService.Models;
using OrderService.Observability;
using OrderService.Types;
using System.Diagnostics;

namespace OrderService.Services;

public class OrdersService(OrderDbContext _db, IMapper _mapper, ILogger<OrdersService> _logger)
{
    public async Task<List<Order>> GetAllAsync()
    {
        try
        {
            var orders = await _db.Orders.Include(o => o.Items).Where(o => o.Active).ToListAsync();
            _logger.LogInformation("Retrieved {OrderCount} active orders.", orders.Count);
            return orders;
        }
        catch (Exception ex)
        {
            Activity.Current?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error occurred while retrieving all active orders.");
            throw;
        }
    }

    public async Task<ApiResponse<Order>> GetByIdAsync(int id)
    {
        try
        {
            var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id && o.Active);
            if (order is null)
            {
                _logger.LogWarning("Order with Id {OrderId} was not found.", id);
                return ApiResponse<Order>.ErrorResponse(Messages.OrderNotFound(id), statusCode: 404);
            }

            _logger.LogInformation("Retrieved Order Id: {OrderId}", id);
            return ApiResponse<Order>.Ok(order, Messages.Success, statusCode: 200);
        }
        catch (Exception ex)
        {
            Activity.Current?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Database error while retrieving Order Id: {OrderId}", id);
            return ApiResponse<Order>.ErrorResponse("An unexpected error occurred while retrieving the order.", statusCode: 500);
        }
    }

    public async Task<ApiResponse<Order>> CreateOrderAsync(OrderAdd model)
    {
        if (model.Items is null || model.Items.Count == 0)
        {
            _logger.LogWarning("CreateOrder failed for {Customer}: empty items.", model.CustomerName);
            return ApiResponse<Order>.ErrorResponse(Messages.EmptyOrderItems, statusCode: 400);
        }

        try
        {
            var order = _mapper.Map<Order>(model);
            order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Created order {OrderId} with total {Total}.", order.Id, order.TotalAmount);
            return ApiResponse<Order>.Ok(order, Messages.OrderCreated, statusCode: 201);
        }
        catch (Exception ex)
        {
            Activity.Current?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Failed to create order for customer {CustomerName}.", model.CustomerName);
            return ApiResponse<Order>.ErrorResponse("Failed to create order due to a server error.", statusCode: 500);
        }
    }

    public async Task<ApiResponse<Order>> EditOrderAsync(EditOrder model)
    {
        if (model == null || model.Id <= 0)
        {
            _logger.LogWarning("EditOrder failed: invalid or missing OrderId ({OrderId}).", model?.Id);
            return ApiResponse<Order>.ErrorResponse("Order Id is required.", statusCode: 400);
        }

        _logger.LogInformation("Editing order {OrderId}.", model.Id);

        using var dbActivity = Telemetry.ActivitySource.StartActivity("Db.LoadAndUpdateOrder");
        dbActivity?.SetTag("order.id", model.Id);

        try
        {
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == model.Id && o.Active);
            if (order is null)
            {
                dbActivity?.SetStatus(ActivityStatusCode.Error, "Order not found");
                _logger.LogWarning("EditOrder failed: active order {OrderId} not found.", model.Id);
                return ApiResponse<Order>.ErrorResponse(Messages.OrderNotFound(model.Id), statusCode: 404);
            }

            _mapper.Map(model, order);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} updated successfully.", order.Id);
            return ApiResponse<Order>.Ok(order, Messages.OrderUpdated, statusCode: 200);
        }
        catch (Exception ex)
        {
            dbActivity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Database error while updating order {OrderId}.", model.Id);
            return ApiResponse<Order>.ErrorResponse("Failed to update order due to a server error.", statusCode: 500);
        }
    }
}
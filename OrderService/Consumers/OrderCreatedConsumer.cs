//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using OrderService.Config;
//using OrderService.Models;
//using RabbitMQ.Client;
//using RabbitMQ.Client.Events;
//using System.Text.Json;

//namespace OrderService.Consumers;

//public sealed class OrderCreatedConsumer : BackgroundService
//{
//    private readonly IConnection _con;
//    private readonly IServiceScopeFactory _scopeFactory;
//    private readonly RabbitMqOptions _options;
//    private readonly ILogger<OrderCreatedConsumer> _logger;

//    public OrderCreatedConsumer(IConnection con, IServiceScopeFactory scopeFactory, IOptions<RabbitMqOptions> options,ILogger<OrderCreatedConsumer> logger)
//    {
//        _con = con;
//        _scopeFactory = scopeFactory;
//        _options = options.Value;
//        _logger = logger;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        await using var channel = await _con.CreateChannelAsync(cancellationToken: stoppingToken);

//        await channel.ExchangeDeclareAsync(
//            exchange: _options.ExchangeName,
//            type: ExchangeType.Direct,
//            durable: true,
//            autoDelete: false,
//            cancellationToken: stoppingToken);

//        await channel.QueueDeclareAsync(
//            queue: _options.QueueName,
//            durable: true,
//            exclusive: false,
//            autoDelete: false,
//            cancellationToken: stoppingToken);

//        await channel.QueueBindAsync(
//            queue: _options.QueueName,
//            exchange: _options.ExchangeName,
//            routingKey: _options.RoutingKey,
//            cancellationToken: stoppingToken);

//        var consumer = new AsyncEventingBasicConsumer(channel);

//        consumer.ReceivedAsync += async (_, ea) =>
//        {
//            try
//            {
//                var payload = JsonSerializer.Deserialize<OrderCreatedEvent>(ea.Body.Span);
//                if (payload is null)
//                {
//                    _logger.LogWarning("Invalid OrderCreatedEvent payload. DeliveryTag: {Tag}", ea.DeliveryTag);
//                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, stoppingToken);
//                    return;
//                }

//                using var scope = _scopeFactory.CreateScope();
//                var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

//                var order = await db.Orders
//                    .AsNoTracking()
//                    .Include(o => o.Items)
//                    .FirstOrDefaultAsync(o => o.Id == payload.OrderId && o.Active, stoppingToken);

//                if (order is null)
//                {
//                    _logger.LogWarning("Worker check: Order {OrderId} not found or inactive.", payload.OrderId);
//                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, stoppingToken);
//                    return;
//                }

//                bool hasInvalidItem = order.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0);
//                bool isHighValue = order.TotalAmount >= 1000m;

//                _logger.LogInformation(
//                    "Order {OrderId} check complete (EventId: {EventId}) -> HasInvalidItem: {HasInvalidItem}, IsHighValue: {IsHighValue}",
//                    order.Id,
//                    payload.EventId,
//                    hasInvalidItem,
//                    isHighValue);

//                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, stoppingToken);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Failed processing OrderCreatedEvent. DeliveryTag: {Tag}", ea.DeliveryTag);
//                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, stoppingToken);
//            }
//        };

//        await channel.BasicConsumeAsync(
//            queue: _options.QueueName,
//            autoAck: false,
//            consumer: consumer,
//            cancellationToken: stoppingToken);

//        await Task.Delay(Timeout.Infinite, stoppingToken);
//    }
//}
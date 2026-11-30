//using Microsoft.Extensions.Options;
//using OrderService.Config;
//using OrderService.Models;
//using RabbitMQ.Client;
//using System.Text.Json;

//namespace OrderService.Publishers;

//public interface IOrderEventPublisher
//{
//    Task PublishOrderCreatedAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken = default);
//}

//public sealed class OrderEventPublisher : IOrderEventPublisher
//{
//    private readonly IConnection _connection;
//    private readonly RabbitMqOptions _options;
//    private readonly ILogger<OrderEventPublisher> _logger;

//    public OrderEventPublisher(IConnection connection,IOptions<RabbitMqOptions> options, ILogger<OrderEventPublisher> logger)
//    {
//        _connection = connection;
//        _options = options.Value;
//        _logger = logger;
//    }

//    public async Task PublishOrderCreatedAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken = default)
//    {
//        await using var channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

//        await channel.ExchangeDeclareAsync(
//            exchange: _options.ExchangeName,
//            type: ExchangeType.Direct,
//            durable: true,
//            autoDelete: false,
//            cancellationToken: cancellationToken);

//        var body = JsonSerializer.SerializeToUtf8Bytes(orderEvent);

//        var props = new BasicProperties
//        {
//            MessageId = orderEvent.EventId.ToString(),
//            ContentType = "application/json",
//            DeliveryMode = DeliveryModes.Persistent
//        };

//        await channel.BasicPublishAsync(
//            exchange: _options.ExchangeName,
//            routingKey: _options.RoutingKey,
//            mandatory: true,
//            basicProperties: props,
//            body: body,
//            cancellationToken: cancellationToken);

//        _logger.LogInformation(
//            "Published OrderCreatedEvent {EventId} for OrderId {OrderId} to exchange {Exchange} with routing key {RoutingKey}",
//            orderEvent.EventId,
//            orderEvent.OrderId,
//            _options.ExchangeName,
//            _options.RoutingKey);
//    }
//}
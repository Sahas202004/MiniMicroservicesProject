using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NotificationService.Configuration;
using NotificationService.Events;
using NotificationService.Events.NotificationService.Events;
using NotificationService.Models;
using NotificationService.Services.Interface;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace NotificationService.RabbitMq
{
    public class OrderPlacedConsumer : BackgroundService
    {
        private readonly RabbitMqSettings _settings;
        private readonly IServiceScopeFactory _scopeFactory;
        private IConnection? _connection;
        private IChannel? _channel;

        public OrderPlacedConsumer(
            IOptions<RabbitMqSettings> options,
            IServiceScopeFactory scopeFactory)
        {
            _settings = options.Value;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await _channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                cancellationToken: stoppingToken);

            await _channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            await _channel.QueueBindAsync(
                queue: _settings.QueueName,
                exchange: _settings.ExchangeName,
                routingKey: _settings.ExchangeName,
                cancellationToken: stoppingToken);


            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                try
                {
                    var body = args.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    var orderPlacedEvent = JsonSerializer.Deserialize<OrderPlacedEvent>(message);

                    if (orderPlacedEvent == null)
                    {
                        await _channel.BasicNackAsync(
                            args.DeliveryTag,
                            multiple: false,
                            requeue: false,
                            cancellationToken: stoppingToken);

                        return;
                    }

                    Console.WriteLine("======================================");
                    Console.WriteLine("New Order Received");
                    Console.WriteLine($"Order Id      : {orderPlacedEvent.OrderId}");
                    Console.WriteLine($"Customer Id   : {orderPlacedEvent.CustomerId}");
                    Console.WriteLine($"Email         : {orderPlacedEvent.CustomerEmail}");
                    Console.WriteLine($"Total Amount  : {orderPlacedEvent.TotalAmount}");
                    Console.WriteLine($"Created At    : {orderPlacedEvent.CreatedAt}");

                    foreach (var item in orderPlacedEvent.Items)
                    {
                        Console.WriteLine(
                            $"{item.ProductName} | Qty: {item.Quantity} | Price: {item.PriceAtPurchase}");
                    }

                    Console.WriteLine("======================================");

                    var emailLog = new EmailLog
                    {
                        Id = Guid.NewGuid(),
                        OrderId = orderPlacedEvent.OrderId,
                        CustomerId = orderPlacedEvent.CustomerId,
                        ToEmail = orderPlacedEvent.CustomerEmail,
                        Subject = "Order Placed Successfully",
                        Body = $"Your order {orderPlacedEvent.OrderId} has been placed successfully.",
                        Status = "Pending",
                        CreatedAt = DateTime.UtcNow
                    };

                    using var scope = _scopeFactory.CreateScope();

                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    await emailService.SaveEmailLogAsync(emailLog);

                    Console.WriteLine("Before SendEmailAsync");

                    await emailService.SendEmailAsync(emailLog, orderPlacedEvent);
                    Console.WriteLine("After SendEmailAsync");

                    await _channel.BasicAckAsync(
                        deliveryTag: args.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex}");

                    await _channel.BasicNackAsync(
                        deliveryTag: args.DeliveryTag,
                        multiple: false,
                        requeue: true,
                        cancellationToken: stoppingToken);
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _settings.MainQueue,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_channel != null)
                await _channel.CloseAsync(cancellationToken);

            if (_connection != null)
                await _connection.CloseAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }
    }
}
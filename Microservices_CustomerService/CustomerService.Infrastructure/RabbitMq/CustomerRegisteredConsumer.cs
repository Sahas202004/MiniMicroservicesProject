using CustomerService.Application.DTOs;
using CustomerService.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;


namespace CustomerService.Infrastructure.RabbitMq
{
    public class CustomerRegisteredConsumer : BackgroundService
    {
        private readonly RabbitMqSettings _settings;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<CustomerRegisteredConsumer> _logger;

        public CustomerRegisteredConsumer(
            IOptions<RabbitMqSettings> options,
            IServiceScopeFactory scopeFactory,
            ILogger<CustomerRegisteredConsumer> logger)
        {
            _settings = options.Value;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            //await channel.ExchangeDeclareAsync(
            //    exchange: _settings.ExchangeName,
            //    type: ExchangeType.Direct,
            //    durable: true);

            //await channel.QueueDeclareAsync(
            //    queue: _settings.QueueName,
            //    durable: true,
            //    exclusive: false,
            //    autoDelete: false);

            //await channel.QueueBindAsync(
            //    queue: _settings.QueueName,
            //    exchange: _settings.ExchangeName,
            //    routingKey: _settings.RoutingKey);

            //Create Consumer
            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                try
                {
                    var body = args.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogInformation(message);
                    var customerEvent =
                        JsonSerializer.Deserialize<CustomerRegisteredEvent>(message);

                    if (customerEvent == null)
                    {
                        await channel.BasicNackAsync(args.DeliveryTag, false, false);
                        return;
                    }

                    using var scope = _scopeFactory.CreateScope();

                    var customerService = scope.ServiceProvider
                        .GetRequiredService<ICustomerService>();

                    await customerService.CreateCustomerAsync(customerEvent);


                    await channel.BasicAckAsync(args.DeliveryTag, false);
                    
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing CustomerRegisteredEvent");

                    await channel.BasicNackAsync(
                        args.DeliveryTag,
                        false,false);
                }
            };

            await channel.BasicConsumeAsync(
                queue: _settings.QueueName,
                autoAck: false,
                consumer: consumer);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
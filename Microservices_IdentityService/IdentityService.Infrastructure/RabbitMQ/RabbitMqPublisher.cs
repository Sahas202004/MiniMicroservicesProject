using System.Text;
using System.Text.Json;
using IdentityService.Application.Interfaces;
using IdentityService.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace IdentityService.Infrastructure.RabbitMQ
{
    public class RabbitMqPublisher : IMessagePublisher
    {
        private readonly RabbitMqSettings _settings;

        public RabbitMqPublisher(IOptions<RabbitMqSettings> options)
        {
            _settings = options.Value;
        }

        public Task PublishAsync<T>(T message)
        {
            try
            {
                Console.WriteLine("PublishAsync Started");

                var factory = new ConnectionFactory
                {
                    HostName = _settings.HostName,
                    UserName = _settings.UserName,
                    Password = _settings.Password
                };

                Console.WriteLine("Factory Created");

                using var connection = factory.CreateConnection();

                Console.WriteLine("Connection Created");

                using var channel = connection.CreateModel();

                Console.WriteLine("Channel Created");

                channel.ExchangeDeclare(
                    exchange: _settings.ExchangeName,
                    type: ExchangeType.Direct,
                    durable: true,
                    autoDelete: false);

                Console.WriteLine("Exchange Declared");

                //channel.QueueDeclare(
                //    queue: _settings.QueueName,
                //    durable: true,
                //    exclusive: false,
                //    autoDelete: false,
                //    arguments: null);

                Console.WriteLine("Queue Declared");

                //channel.QueueBind(
                //    queue: _settings.QueueName,
                //    exchange: _settings.ExchangeName,
                //    routingKey: _settings.RoutingKey);

                Console.WriteLine("Queue Bound");

                var json = JsonSerializer.Serialize(message);

                var body = Encoding.UTF8.GetBytes(json);

                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                channel.BasicPublish(
                    exchange: _settings.ExchangeName,
                    routingKey: _settings.RoutingKey,
                    basicProperties:properties,
                    body: body);

                Console.WriteLine("Message Published");

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
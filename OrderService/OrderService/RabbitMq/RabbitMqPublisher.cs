using Microsoft.Extensions.Options;
using OrderService.Configurations;
using OrderService.Services.ServiceInterface;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderService.RabbitMq
{
    public class RabbitMqPublisher : IRabbitMqPublisher
    {
        private readonly RabbitMqSettings _settings;

        public RabbitMqPublisher(IOptions<RabbitMqSettings> options)
        {
            _settings = options.Value;
        }

        public async Task PublishAsync<T>(T message)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName=_settings.UserName,
                Password=_settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(
                exchange:_settings.ExchangeName,
                type:ExchangeType.Direct,
                durable:true,
                autoDelete:false
                );

            //await channel.QueueDeclareAsync(
            //    queue:_settings.QueueName,
            //    durable:true,
            //    exclusive:false,
            //    autoDelete:false,
            //    arguments:null
            //    );

            //await channel.QueueBindAsync(
            //    queue: _settings.QueueName,
            //    exchange: _settings.ExchangeName,
            //    routingKey: _settings.RoutingKey
            //    );

            var json = JsonSerializer.Serialize(message);
            var body=Encoding.UTF8.GetBytes(json);
            var basicProperties = new BasicProperties
            {
                Persistent = true
            };

            await channel.BasicPublishAsync(
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                mandatory: false,
                basicProperties: basicProperties,
                body: body);
        }
    }
}

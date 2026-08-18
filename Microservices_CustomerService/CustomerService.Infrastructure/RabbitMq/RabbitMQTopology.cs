
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CustomerService.Infrastructure.RabbitMq;

public class RabbitMqTopology
{
    private readonly RabbitMqSettings _settings;

    public RabbitMqTopology(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    public async Task InitializeAsync()
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true);

        var mainQueueArguments = new Dictionary<string, object?>
        {
            { "x-dead-letter-exchange", _settings.ExchangeName },
            { "x-dead-letter-routing-key", _settings.RetryRoutingKey }
        };

        await channel.QueueDeclareAsync(
            queue: _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: mainQueueArguments);

        var retryArguments = new Dictionary<string, object?>
        {
            { "x-message-ttl", _settings.RetryDelayMilliseconds },
            { "x-dead-letter-exchange", _settings.ExchangeName },
            { "x-dead-letter-routing-key", _settings.RoutingKey }
        };
       
        await channel.QueueDeclareAsync(
            queue: _settings.RetryQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: retryArguments);

        await channel.QueueBindAsync(
            queue: _settings.QueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.RoutingKey);

        await channel.QueueBindAsync(
            queue: _settings.RetryQueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.RetryRoutingKey);
    }
}
public class RabbitMqSettings
{
    public string HostName { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;

    public string ExchangeName { get; set; } = default!;

    public string QueueName { get; set; } = default!;
    public string RetryQueueName { get; set; } = default!;

    public string RoutingKey { get; set; } = default!;
    public string RetryRoutingKey { get; set; } = default!;

    public int RetryDelayMilliseconds { get; set; }
}
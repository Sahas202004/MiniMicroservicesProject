namespace OrderService.Services.ServiceInterface
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync<T>(T message);
    }
}

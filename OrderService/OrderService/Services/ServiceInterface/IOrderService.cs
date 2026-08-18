using OrderService.Dtos;
using OrderService.Enums;

namespace OrderService.Services.ServiceInterface
{
    public interface IOrderService
    {
        Task<OrderResponseDto> PlaceOrderAsync(OrderRequestDto request);

        Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();

        Task<OrderResponseDto?> GetOrderByIdAsync(Guid id);

        Task<bool> DeleteOrderAsync(Guid id);

        Task<IQueryable<OrderResponseDto>> GetOrderByStatusAsync(OrderStatus status);
    }
}

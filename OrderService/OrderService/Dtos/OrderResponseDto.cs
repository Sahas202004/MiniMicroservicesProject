using OrderService.Enums;

namespace OrderService.Dtos
{
    public class OrderResponseDto
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }
        public string? Email { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<OrderItemResponseDto> Items { get; set; } = new();
    }
}

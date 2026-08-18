namespace OrderService.Dtos
{
    public class OrderRequestDto
    {
        public Guid CustomerId { get; set; }
        public string? Email { get; set; }

        public List<OrderItemRequestDto> Items { get; set; } = new();
    }
}
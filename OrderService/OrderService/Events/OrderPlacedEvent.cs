namespace OrderService.Events
{
    public class OrderPlacedEvent
    {
        public Guid OrderId { get; set; }

        public Guid CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CustomerEmail { get; set; }
        public List<OrderItemEvent> Items { get; set; } = new();
    }
}

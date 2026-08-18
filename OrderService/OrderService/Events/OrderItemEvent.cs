namespace OrderService.Events
{
    public class OrderItemEvent
    {
        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal PriceAtPurchase { get; set; }

        public int Quantity { get; set; }
    }
}

namespace OrderService.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal PriceAtPurchase { get; set; }

        public int Quantity { get; set; }

        public decimal SubTotal => PriceAtPurchase * Quantity;

        public Order? Order { get; set; }
    }
}

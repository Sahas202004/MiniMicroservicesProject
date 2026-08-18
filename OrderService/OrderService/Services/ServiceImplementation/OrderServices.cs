using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Dtos;
using OrderService.Enums;
using OrderService.Events;
using OrderService.Models;
using OrderService.Services.ServiceInterface;

namespace OrderService.Services.ServiceImplementation
{
    public class OrderServices : IOrderService
    {
        private readonly OrderDbContext _context;
        private readonly IRabbitMqPublisher _publisher;

        public OrderServices(OrderDbContext context,IRabbitMqPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        public async Task<OrderResponseDto> PlaceOrderAsync(OrderRequestDto request)
        {
            var order = new Order
            {
                CustomerId = request.CustomerId,
                Email=request.Email,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in request.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    PriceAtPurchase = item.PriceAtPurchase,
                    Quantity = item.Quantity
                });
            }

            order.TotalAmount = order.OrderItems.Sum(x => x.SubTotal);

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            var orderPlacedEvent = new OrderPlacedEvent
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                CustomerEmail=order.Email,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(x => new OrderItemEvent
                {
                    ProductId = x.ProductId,
                    PriceAtPurchase=x.PriceAtPurchase,
                    ProductName=x.ProductName,
                    Quantity=x.Quantity
                }).ToList()
            };
            await _publisher.PublishAsync(orderPlacedEvent);

            return await GetOrderByIdAsync(order.Id)
                ?? throw new Exception("Order not found.");
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(x => x.OrderItems)
                .Select(x => new OrderResponseDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Email=x.Email,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    Items = x.OrderItems.Select(i => new OrderItemResponseDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        PriceAtPurchase = i.PriceAtPurchase,
                        Quantity = i.Quantity,
                        SubTotal = i.SubTotal
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(Guid id)
        {
            var result= await _context.Orders
                .Include(x => x.OrderItems)
                .Where(x => x.Id == id)
                .Select(x => new OrderResponseDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Email=x.Email,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    Items = x.OrderItems.Select(i => new OrderItemResponseDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        PriceAtPurchase = i.PriceAtPurchase,
                        Quantity = i.Quantity,
                        SubTotal = i.SubTotal
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return false;

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IQueryable<OrderResponseDto>> GetOrderByStatusAsync(OrderStatus status)
        {
            IQueryable<OrderResponseDto> result = _context.Orders
                //.Include(x => x.OrderItems)
                .Where(x => x.Status == status)
                .Select(x => new OrderResponseDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CreatedAt = x.CreatedAt,
                    Email = x.Email,
                    Status = status,
                    Items = x.OrderItems.Select(i => new OrderItemResponseDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        PriceAtPurchase = i.PriceAtPurchase,
                        SubTotal = i.SubTotal
                    }).ToList()
                });

            if (!result.Any())
            {
                return null;
            }

            return result;
        }
    }
}

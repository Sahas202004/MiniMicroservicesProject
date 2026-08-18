using ProductService.Data;
using ProductService.DTOs;
using ProductService.Models;
using ProductService.Services.ServiceInterface;
using Microsoft.EntityFrameworkCore;

namespace ProductService.Services.ServiceImplementation
{
    public class ProductServices : IProductService
    {
        private readonly ProductDbContext _context;

        public ProductServices(ProductDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> AddProductAsync(ProductRequestDto request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                QuantityInStock = request.QuantityInStock
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                IsActive = product.IsActive
            };
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            return await _context.Products
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(Guid id)
        {
            return await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    IsActive = p.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductResponseDto?> UpdateProductAsync(Guid id, ProductRequestDto request)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return null;

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.QuantityInStock = request.QuantityInStock;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                IsActive = product.IsActive
            };
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return false;

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

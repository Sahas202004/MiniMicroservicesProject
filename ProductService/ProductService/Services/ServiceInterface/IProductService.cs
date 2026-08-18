using ProductService.DTOs;

namespace ProductService.Services.ServiceInterface
{
    public interface IProductService
    {
        Task<ProductResponseDto> AddProductAsync(ProductRequestDto request);

        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

        Task<ProductResponseDto?> GetProductByIdAsync(Guid id);

        Task<ProductResponseDto?> UpdateProductAsync(Guid id, ProductRequestDto request);

        Task<bool> DeleteProductAsync(Guid id);
    }
}

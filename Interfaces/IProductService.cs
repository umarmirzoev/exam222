using WebApi.DTOs;

namespace WebApi.Services;

public interface IProductService
{
    Task<Response<string>> AddProductAsync(CreateProductDto dto);
    Task<Response<ProductDto>> GetProductByIdAsync(int id);
    Task<List<ProductDto>> GetProducts();
    Task<Response<string>> UpdateAsync(int id, CreateProductDto dto);
    Task<Response<string>> DeleteAsync(int id);
}

using WebApi.DTOs;

namespace WebApi.Services;

public interface ICategoryService
{
    Task<Response<string>> AddCategoryAsync(CreateCategoryDto dto);
    Task<Response<CategoryDto>> GetCategoryByIdAsync(int id);
    Task<List<CategoryDto>> GetCategories();
    Task<Response<string>> UpdateAsync(int id, CreateCategoryDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
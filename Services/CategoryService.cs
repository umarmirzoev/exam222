using System.Net;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Services;

public class CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger) : ICategoryService
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<CategoryService> _logger = logger;

    public async Task<Response<string>> AddCategoryAsync(CreateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return new Response<string>(HttpStatusCode.BadRequest, "Category name is required");
            }

            var category = new Category { Name = dto.Name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Category was added successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<CategoryDto>> GetCategoryByIdAsync(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return new Response<CategoryDto>(HttpStatusCode.NotFound, $"There is no such Category with this id {id}");
            }

            var dto = new CategoryDto { Id = category.Id, Name = category.Name };
            return new Response<CategoryDto>(HttpStatusCode.OK, "The data that you were searching for:", dto);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<CategoryDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<CategoryDto>> GetCategories()
    {
        var categories = await _context.Categories
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
            .ToListAsync();
        return categories;
    }

    public async Task<Response<string>> UpdateAsync(int id, CreateCategoryDto dto)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return new Response<string>(HttpStatusCode.NotFound, "Category not found");
            }

            category.Name = dto.Name;
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Category updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return new Response<string>(HttpStatusCode.NotFound, $"There is no such Category with this {id} id");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Category was deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}
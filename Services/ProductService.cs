using System.Net;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Services;

public class ProductService(ApplicationDbContext context, ILogger<ProductService> logger) : IProductService
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<ProductService> _logger = logger;

    public async Task<Response<string>> AddProductAsync(CreateProductDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return new Response<string>(HttpStatusCode.BadRequest, "Product name is required");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                return new Response<string>(HttpStatusCode.BadRequest, "Category not found");
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Product was added successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<ProductDto>> GetProductByIdAsync(int id)
    {
        try
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return new Response<ProductDto>(HttpStatusCode.NotFound, $"There is no such Product with this id {id}");
            }

            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category!.Name
            };

            return new Response<ProductDto>(HttpStatusCode.OK, "The data that you were searching for:", dto);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<ProductDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<ProductDto>> GetProducts()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name
            })
            .ToListAsync();
        return products;
    }

    public async Task<Response<string>> UpdateAsync(int id, CreateProductDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return new Response<string>(HttpStatusCode.NotFound, "Product not found");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                return new Response<string>(HttpStatusCode.BadRequest, "Category not found");
            }

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Product updated successfully");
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
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return new Response<string>(HttpStatusCode.NotFound, $"There is no such Product with this {id} id");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            
            return new Response<string>(HttpStatusCode.OK, "Product was deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}
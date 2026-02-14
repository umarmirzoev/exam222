using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddAsync(CreateProductDto dto)
    {
        return await productService.AddProductAsync(dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> Update(int id, CreateProductDto dto)
    {
        return await productService.UpdateAsync(id, dto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> Delete(int id)
    {
        return await productService.DeleteAsync(id);
    }

    [HttpGet]
    public async Task<List<ProductDto>> GetAll()
    {
        return await productService.GetProducts();
    }

    [HttpGet("{id}")]
    public async Task<Response<ProductDto>> GetById(int id)
    {
        return await productService.GetProductByIdAsync(id);
    }
}
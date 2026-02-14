using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddAsync(CreateCategoryDto dto)
    {
        return await categoryService.AddCategoryAsync(dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> Update(int id, CreateCategoryDto dto)
    {
        return await categoryService.UpdateAsync(id, dto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> Delete(int id)
    {
        return await categoryService.DeleteAsync(id);
    }

    [HttpGet]
    public async Task<List<CategoryDto>> GetAll()
    {
        return await categoryService.GetCategories();
    }

    [HttpGet("{id}")]
    public async Task<Response<CategoryDto>> GetById(int id)
    {
        return await categoryService.GetCategoryByIdAsync(id);
    }
}
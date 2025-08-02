using Microsoft.AspNetCore.Mvc;
using OrderSystem.Models.Dtos.Category;
using OrderSystem.Services.Interfaces;

namespace OrderSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto createCategoryDto)
    {
        var categoryId = await _categoryService.CreateCategory("000", createCategoryDto);

        if (categoryId == null)
        {
            return BadRequest(new {
                Message = "Erro ao criar categoria."
            });
        }
        
        return Ok(new { Id = categoryId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllCategories();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var category = await _categoryService.GetCategory(id);

        if (category == null)
        {
            return NotFound(new { Message = "A categoria não foi encontrada" });
        }
        
        return Ok(category);
    }
}
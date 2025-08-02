using OrderSystem.Models;
using OrderSystem.Models.Dtos.Category;

namespace OrderSystem.Services.Interfaces;

public interface ICategoryService
{
    public Task<string?> CreateCategory(string userId, CreateCategoryDto categoryDto);
    public Task<Category?> GetCategory(string categoryId);
    public Task<Category?> GetCategoryBySlug(string slug);
    
    public Task<List<Category>?> GetAllCategories();
}
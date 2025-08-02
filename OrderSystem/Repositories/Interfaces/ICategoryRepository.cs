using OrderSystem.Models;
using OrderSystem.Models.Dtos.Category;

namespace OrderSystem.Repositories.Interfaces;

public interface ICategoryRepository
{
    public Task<Category?> Get(string categoryId);
    public Task<Category?> GetByName(string name);
    public Task<Category?> GetBySlug(string slug);
    
    public Task<List<Category>?> GetAll();
    
    public Task<Category?> Add(Category category);
    public Task<Category?> Update(string categoryId, UpdateCategoryDto updateCategoryDto);
    public Task Delete(string categoryId);
}
using Microsoft.EntityFrameworkCore;
using OrderSystem.Context;
using OrderSystem.Models;
using OrderSystem.Models.Dtos.Category;
using OrderSystem.Repositories.Interfaces;

namespace OrderSystem.Repositories;

public class CategoryRepository : RepositoryBase, ICategoryRepository
{
    private DbSet<Category> _categories;
    
    public CategoryRepository(AppDatabaseContext context) : base(context)
    {
        _categories = context.Categories;
    }

    public async Task<Category?> Get(string categoryId)
    {
        return await _categories.FindAsync(categoryId);
    }

    public async Task<Category?> GetByName(string name)
    {
        return await _categories.FirstOrDefaultAsync(c => c.Name == name);
    }

    public async Task<Category?> GetBySlug(string slug)
    {
        return await _categories.FirstOrDefaultAsync(c => c.Slug == slug);
    }

    public async Task<List<Category>?> GetAll()
    {
        return await _categories.ToListAsync();
    }

    public async Task<Category?> Add(Category category)
    {
        if (await GetByName(category.Name) != null) return null;
        if (await GetBySlug(category.Slug) != null) return null;

        var entry = await _categories.AddAsync(category);

        await _context.SaveChangesAsync();

        return entry.Entity;
    }

    public async Task<Category?> Update(string categoryId, UpdateCategoryDto updateCategoryDto)
    {
        var category = await Get(categoryId);
        
        if (category == null) return null;
        
        category.Description = updateCategoryDto.Description;

        var entry = _categories.Update(category);
        
        await _context.SaveChangesAsync();
        
        return entry.Entity;
    }

    public async Task Delete(string categoryId)
    {
        var category = await Get(categoryId);
        if (category == null) return;

        _categories.Remove(category);
        
        await _context.SaveChangesAsync();
    }
}
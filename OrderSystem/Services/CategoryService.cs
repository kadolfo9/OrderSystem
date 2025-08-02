using MassTransit;
using OrderSystem.Events.Category;
using OrderSystem.Models;
using OrderSystem.Models.Dtos.Category;
using OrderSystem.Repositories.Interfaces;
using OrderSystem.Services.Interfaces;

namespace OrderSystem.Services;

public class CategoryService : ICategoryService
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(IPublishEndpoint publishEndpoint, ICategoryRepository categoryRepository)
    {
        _publishEndpoint = publishEndpoint;
        _categoryRepository = categoryRepository;
    }

    public async Task<string?> CreateCategory(string userId, CreateCategoryDto createCategoryDto)
    {
        var categoryId = Guid.NewGuid().ToString();

        await _categoryRepository.Add(new Category
        {
            Id = categoryId,
            Name = createCategoryDto.Name,
            Description = createCategoryDto.Description,
            Slug = createCategoryDto.Slug
        });

        var categoryEvent = new CreateCategoryEvent(
            categoryId,
            createCategoryDto.Name,
            createCategoryDto.Description,
            createCategoryDto.Slug
        );
        
        await _publishEndpoint.Publish(categoryEvent);
        
        return categoryId;
    }

    public async Task<Category?> GetCategory(string categoryId)
    {
        return await _categoryRepository.Get(categoryId);
    }

    public async Task<Category?> GetCategoryBySlug(string slug)
    {
        return await _categoryRepository.GetBySlug(slug);
    }

    public async Task<List<Category>?> GetAllCategories()
    {
        return await _categoryRepository.GetAll();
    }
}
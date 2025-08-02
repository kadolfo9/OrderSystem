namespace OrderSystem.Events.Category;

public record CreateCategoryEvent(
    string CategoryId,
    string Name,
    string? Description,
    string Slug
);
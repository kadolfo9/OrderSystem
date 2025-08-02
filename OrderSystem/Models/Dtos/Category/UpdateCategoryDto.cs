using System.ComponentModel.DataAnnotations;

namespace OrderSystem.Models.Dtos.Category;

public class UpdateCategoryDto
{
    public string? Description { get; set; }
}
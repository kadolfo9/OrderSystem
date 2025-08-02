using System.ComponentModel.DataAnnotations;

namespace OrderSystem.Models.Dtos.Category;

public class CreateCategoryDto
{
    public string? Id { get; set; }
    
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Name { get; set; }
    
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "O acrônimo é obrigatório.")]
    public string Slug { get; set; }
}
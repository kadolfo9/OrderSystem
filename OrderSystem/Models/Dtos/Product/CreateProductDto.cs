using System.ComponentModel.DataAnnotations;

namespace OrderSystem.Models.Dtos.Product;

public class CreateProductDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "O preço é obrigatório.")]
    public decimal Price { get; set; }
    
    [MaxLength(300)]
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "O produto precisa de uma categoria.")]
    public string CategoryId { get; set; }
    
    public string? Image { get; set; }

    public int Stock { get; set; } = 0;
}
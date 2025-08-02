using System.ComponentModel.DataAnnotations;

namespace OrderSystem.Models;

public class Product
{
    public string Id { get; set; }
    
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "O preço é obrigatório.")]
    public decimal Price { get; set; }
    
    public string? Description { get; set; }
    
    public Category? Category { get; set; }
    public string? Image { get; set; }
    
    public int Stock { get; set; }
}
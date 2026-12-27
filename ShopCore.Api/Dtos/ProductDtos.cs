using System.ComponentModel.DataAnnotations;

namespace ShopCore.Api.Dtos;

// Form customer fills to create a product. No Id — database gives Id.
public class CreateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }
}

// What shop shows back to customer.
public record ProductResponse(int Id, string Name, decimal Price);
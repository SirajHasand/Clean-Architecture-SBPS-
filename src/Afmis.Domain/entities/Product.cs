using System.ComponentModel.DataAnnotations;

namespace Afmis.Domain.Entities;

public class Product : BaseEntity<int>, ISoftDeletable
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public List<ProductDetail> ProductDetails { get; set; } = [];
}
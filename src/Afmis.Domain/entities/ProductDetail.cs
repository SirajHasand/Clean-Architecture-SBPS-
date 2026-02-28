namespace Afmis.Domain.Entities;

public class ProductDetail : BaseEntity<int>
{
    public int ProductId { get; set; }
    public string Description { get; set; }
    public Product Product { get; set; }
}
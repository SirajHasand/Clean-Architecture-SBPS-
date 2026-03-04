namespace Afmis.Domain.Entities;

  public class CustomerDetails : BaseEntity<int>
{
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsDeleted { get; set; } 

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } 
}
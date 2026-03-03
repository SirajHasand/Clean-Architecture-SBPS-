namespace Afmis.Domain.Entities;

  public class CustomerDetails : BaseEntity<int>
{
    public string Name { get; set; }  // duplicate of the Name property in Customer, but you can keep it if you want to store additional details specific to the CustomerDetails entity
    public string PhoneNumber { get; set; }
    public bool IsDeleted { get; set;} 
    public Customer customer { get; set; } // this is the navigation property to the Customer entity
   
}
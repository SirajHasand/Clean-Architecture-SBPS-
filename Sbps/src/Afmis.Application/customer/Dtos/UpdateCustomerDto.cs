namespace Afmis.Application.customer.Dtos
{
    public class UpdateCustomerDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsDeleted { get; set; }
    }
}
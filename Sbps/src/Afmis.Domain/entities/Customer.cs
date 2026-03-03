
namespace Afmis.Domain.Entities
{
    public class Customer : BaseEntity<int>, IsSoftDelete
    {
        public string Name { get; set; }

        public string Email { get; set; }
        public bool IsDeleted { get; set; }
    }
}
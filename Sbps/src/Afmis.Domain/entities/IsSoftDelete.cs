namespace Afmis.Domain.Entities
{
    public interface IsSoftDelete
    {
        bool IsDeleted { get; set; }
    }
}
namespace Afmis.Common.BaseEntities;

public interface IEntity<TId> : IEquatable<IEntity<TId>>
{
    public TId Id { get; protected set; }
}

namespace Afmis.Common.Handlers
{
    public interface IQueryHandler<in T, TResult>
    {
        ValueTask<TResult> Handle(T query, CancellationToken ct);
    }
}
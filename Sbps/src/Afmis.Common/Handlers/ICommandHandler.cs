namespace Afmis.Common.Handlers
{
    public interface ICommandHandler<in T>
    {
        ValueTask Handle(T command, CancellationToken token);
    }
}
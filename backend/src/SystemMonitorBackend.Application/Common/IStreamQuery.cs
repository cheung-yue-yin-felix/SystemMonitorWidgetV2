namespace SystemMonitorBackend.Application.Common;

public interface IStreamQuery<TResult>;

public interface IStreamQueryHandler<in TQuery, TResult> where TQuery : IStreamQuery<TResult>
{
    IAsyncEnumerable<TResult> Handle(TQuery query, CancellationToken cancellationToken);
}
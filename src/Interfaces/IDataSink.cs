namespace ETL_CLI.Interfaces;

public interface IDataSink
{
    Task WriteAsync(IAsyncEnumerable<object> data, CancellationToken cancellationToken = default);
}
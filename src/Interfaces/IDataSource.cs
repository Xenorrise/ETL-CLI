namespace ETL_CLI.Interfaces;

public interface IDataSource
{
    IAsyncEnumerable<object> GetDataAsync(CancellationToken cancellationToken = default);
}
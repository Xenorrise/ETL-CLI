namespace ETL_CLI.Core;

public class EtlContext
{
    public IAsyncEnumerable<object> DataStream { get; set; } = AsyncEnumerable.Empty<object>();
    public CancellationToken CancellationToken { get; set; } = CancellationToken.None;
    public Dictionary<string, object> Metadata { get; } = new();
    public bool IsFaulted { get; set; }
    public Exception? Error { get; set; }
}
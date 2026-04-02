using ETL_CLI.Interfaces;

namespace ETL_CLI.Sinks;
public class CsvDataSink : IDataSink
{
    private readonly string _filePath;

    public CsvDataSink(string filePath)
    {
        _filePath = filePath;
    }

    public async Task WriteAsync(IAsyncEnumerable<object> data, CancellationToken cancellationToken = default)
    {
        using var writer = new StreamWriter(_filePath);
        bool headerWritten = false;

        await foreach (var item in data.WithCancellation(cancellationToken))
        {
            if (item is not IDictionary<string, object> dict)
                continue;

            if (!headerWritten)
            {
                var headers = dict.Keys.ToArray();
                await writer.WriteLineAsync(string.Join(",", headers));
                headerWritten = true;
            }

            var values = dict.Values.Select(v => v?.ToString() ?? "").ToArray();
            await writer.WriteLineAsync(string.Join(",", values));
        }
    }
}
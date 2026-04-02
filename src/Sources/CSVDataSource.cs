using System.Runtime.CompilerServices;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Sources;

public class CsvDataSource : IDataSource
{
    private readonly string _filePath;

    public CsvDataSource(string filePath)
    {
        _filePath = filePath;
    }

    public async IAsyncEnumerable<object> GetDataAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(_filePath);
        string? line;
        string[]? headers = null;
        bool isHeader = true;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            if (isHeader)
            {
                headers = line.Split(',');
                isHeader = false;
                continue;
            }

            var values = line.Split(',');
            var record = new Dictionary<string, object>();
            for (int i = 0; i < headers!.Length && i < values.Length; i++)
            {
                record[headers[i]] = values[i];
            }
            yield return record;
        }
    }
}
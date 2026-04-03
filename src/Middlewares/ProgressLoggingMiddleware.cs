using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class ProgressLoggingMiddleware : IMiddleware<EtlContext>
{
    private readonly int _logInterval;

    public ProgressLoggingMiddleware(int logInterval = 1000)
    {
        _logInterval = logInterval;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        var progressStream = LogProgress(context.DataStream);
        context.DataStream = progressStream;
        return await next(context);
    }

    private async IAsyncEnumerable<object> LogProgress(IAsyncEnumerable<object> source)
    {
        int count = 0;
        await foreach (var item in source)
        {
            count++;
            if (count % _logInterval == 0)
            {
                Console.WriteLine($"Обработано записей: {count}");
            }
            yield return item;
        }
        Console.WriteLine($"Всего обработано записей: {count}");
    }
}
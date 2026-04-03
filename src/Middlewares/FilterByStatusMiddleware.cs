using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class FilterByStatusMiddleware : IMiddleware<EtlContext>
{
    private readonly string _allowedStatus;

    public FilterByStatusMiddleware(string allowedStatus = "completed")
    {
        _allowedStatus = allowedStatus;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = FilterStream(context.DataStream);
        return await next(context);
    }

    private async IAsyncEnumerable<object> FilterStream(IAsyncEnumerable<object> source)
    {
        await foreach (var item in source)
        {
            if (item is IDictionary<string, object> dict &&
                dict.TryGetValue("Status", out var status) &&
                status?.ToString() == _allowedStatus)
            {
                yield return item;
            }
        }
    }
}
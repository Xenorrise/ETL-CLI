using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class NormalizeDateMiddleware : IMiddleware<EtlContext>
{
    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = NormalizeStream(context.DataStream);
        return await next(context);
    }

    private async IAsyncEnumerable<object> NormalizeStream(IAsyncEnumerable<object> source)
    {
        await foreach (var item in source)
        {
            if (item is IDictionary<string, object> dict && dict.ContainsKey("Date"))
            {
                var rawDate = dict["Date"]?.ToString();
                if (DateTime.TryParse(rawDate, out var dt))
                {
                    dict["Date"] = dt.ToString("yyyy-MM-ddTHH:mm:ssZ");
                }
            }
            yield return item;
        }
    }
}
using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class TransformMiddleware : IMiddleware<EtlContext>
{
    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = TransformStream(context.DataStream);
        return await next(context);
    }

    private async IAsyncEnumerable<object> TransformStream(IAsyncEnumerable<object> source)
    {
        await foreach (var item in source)
        {
            if (item is IDictionary<string, object> dict)
            {
                // Пример: преобразуем поле Date в единый формат, если оно есть
                if (dict.TryGetValue("Date", out var dateValue) && dateValue is string dateStr)
                {
                    if (DateTime.TryParse(dateStr, out var dt))
                        dict["Date"] = dt.ToString("yyyy-MM-dd HH:mm:ss");
                }
                yield return dict;
            }
            else
            {
                yield return item;
            }
        }
    }
}
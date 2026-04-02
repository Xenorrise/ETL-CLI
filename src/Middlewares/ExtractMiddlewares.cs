using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class ExtractMiddleware : IMiddleware<EtlContext>
{
    private readonly IDataSource _source;

    public ExtractMiddleware(IDataSource source)
    {
        _source = source;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = _source.GetDataAsync(context.CancellationToken);
        return await next(context);
    }
}
using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class LoadMiddleware : IMiddleware<EtlContext>
{
    private readonly IDataSink _sink;

    public LoadMiddleware(IDataSink sink)
    {
        _sink = sink;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        await _sink.WriteAsync(context.DataStream, context.CancellationToken);
        return await next(context);
    }
}
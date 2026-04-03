using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class ErrorHandlingMiddleware : IMiddleware<EtlContext>
{
    private readonly ILogger _logger;

    public ErrorHandlingMiddleware(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        try
        {
            return await next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке конвейера");
            context.IsFaulted = true;
            context.Error = ex;
            return context;
        }
    }
}
using ETL_CLI.Core;
using ETL_CLI.Interfaces;
using ETL_CLI.Middlewares;

public class ValidationOnlyPipelineStrategy : IPipelineStrategy
{
    private readonly IDataSource _source;
    private readonly ILogger _logger;

    public ValidationOnlyPipelineStrategy(IDataSource source, ILogger logger)
    {
        _source = source;
        _logger = logger;
    }

    public Pipeline<EtlContext> Build()
    {
        var pipeline = new Pipeline<EtlContext>();
        pipeline
            .Use(new ErrorHandlingMiddleware(_logger))
            .Use(new ExtractMiddleware(_source))
            .Use(new ValidateMiddleware())
            .Use(new ProgressLoggingMiddleware(100));
        // без Load – данные просто проходят валидацию и отбрасываются
        return pipeline;
    }
}
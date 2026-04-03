using ETL_CLI.Core;
using ETL_CLI.Interfaces;
using ETL_CLI.Middlewares;

namespace ETL_CLI.Strategies;

public class FullPipelineStrategy : IPipelineStrategy
{
    private readonly IDataSource _source;
    private readonly IDataSink _sink;
    private readonly IProductLookup _productLookup;
    private readonly ILogger _logger;

    public FullPipelineStrategy(IDataSource source, IDataSink sink, IProductLookup productLookup, ILogger logger)
    {
        _source = source;
        _sink = sink;
        _productLookup = productLookup;
        _logger = logger;
    }

    public Pipeline<EtlContext> Build()
    {
        var pipeline = new Pipeline<EtlContext>();
        pipeline
            .Use(new ErrorHandlingMiddleware(_logger))
            .Use(new ExtractMiddleware(_source))
            .Use(new ValidateMiddleware())
            .Use(new FilterByStatusMiddleware("completed"))
            .Use(new NormalizeDateMiddleware())
            .Use(new EnrichProductNameMiddleware(_productLookup))
            .Use(new ProgressLoggingMiddleware(500))
            .Use(new LoadMiddleware(_sink));
        return pipeline;
    }
}
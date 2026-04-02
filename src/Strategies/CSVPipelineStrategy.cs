using ETL_CLI.Core;
using ETL_CLI.Interfaces;
using ETL_CLI.Middlewares;

public class CsvPipelineStrategy : IPipelineStrategy
{
    private readonly IDataSource _source;
    private readonly IDataSink _sink;

    public CsvPipelineStrategy(IDataSource source, IDataSink sink)
    {
        _source = source;
        _sink = sink;
    }

    public Pipeline<EtlContext> Build()
    {
        var pipeline = new Pipeline<EtlContext>();
        pipeline
            .Use(new ExtractMiddleware(_source))
            .Use(new TransformMiddleware())
            .Use(new LoadMiddleware(_sink));
        return pipeline;
    }
}
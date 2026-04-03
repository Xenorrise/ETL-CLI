using ETL_CLI.Core;

namespace ETL_CLI.Interfaces;

// Strategy pattern
public interface IPipelineStrategy
{
    Pipeline<EtlContext> Build();
}
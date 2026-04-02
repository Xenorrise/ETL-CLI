using ETL_CLI.Core;

namespace ETL_CLI.Interfaces;

public interface IPipelineStrategy
{
    Pipeline<EtlContext> Build();
}
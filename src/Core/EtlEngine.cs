using ETL_CLI.Interfaces;

namespace ETL_CLI.Core;

public class EtlEngine
{
	private readonly IPipelineStrategy _strategy;

	public EtlEngine(IPipelineStrategy strategy)
	{
		_strategy = strategy;
	}

	public async Task RunAsync()
	{
		var pipeline = _strategy.Build();
		var context = new EtlContext();
		var result = await pipeline.ExecuteAsync(context);
		Console.WriteLine("ETL completed");
	}
}
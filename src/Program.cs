using ETL_CLI.Core;
using ETL_CLI.Interfaces;
using ETL_CLI.Middlewares;
using ETL_CLI.Sinks;
using ETL_CLI.Sources;
using ETL_CLI.Strategies;

namespace ETL_CLI;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var sourcePath = args.Length > 0 ? args[0] : "datasets/transactions.csv";
        var sinkPath = args.Length > 1 ? args[1] : "datasets/output.csv";
        var strategyName = args.Length > 2 ? args[2] : "full";

        var source = new CsvDataSource(sourcePath);
        var sink = new CsvDataSink(sinkPath);
        var productLookup = new DummyProductLookup();
        var logger = new ConsoleLogger();

        IPipelineStrategy strategy = strategyName switch
        {
            "full" => new FullPipelineStrategy(source, sink, productLookup, logger),
            "validate" => new ValidationOnlyPipelineStrategy(source, logger),
            _ => new FullPipelineStrategy(source, sink, productLookup, logger)
        };

        var pipeline = strategy.Build();
        var context = new EtlContext
        {
            CancellationToken = CancellationToken.None
        };

        var result = await pipeline.ExecuteAsync(context);

        if (result.IsFaulted)
        {
            Console.WriteLine($"Конвейер завершился с ошибкой: {result.Error?.Message}");
        }
        else
        {
            Console.WriteLine("Обработка успешно завершена.");
            if (result.Metadata.TryGetValue("ProcessedRecordCount", out var count))
                Console.WriteLine($"Обработано записей: {count}");
            if (result.Metadata.TryGetValue("TotalAmountUSD", out var total))
                Console.WriteLine($"Общая сумма (USD): {total}");
        }
    }
}
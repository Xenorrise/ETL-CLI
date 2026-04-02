using ETL_CLI.Core;
using ETL_CLI.Interfaces;
using ETL_CLI.Sinks;
using ETL_CLI.Sources;

namespace ETL_CLI;

public class Program
{
    public static async Task Main(string[] args)
    {
        // 1. Определяем источник и приемник
        var source = new CsvDataSource("input.csv");
        var sink = new CsvDataSink("output.csv");

        // 2. Создаем стратегию
        IPipelineStrategy strategy = new CsvPipelineStrategy(source, sink);

        // 3. Строим и выполняем конвейер
        var pipeline = strategy.Build();
        var context = new EtlContext
        {
            CancellationToken = CancellationToken.None
        };

        await pipeline.ExecuteAsync(context);

        Console.WriteLine("Обработка завершена.");
    }
}

using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class EnrichProductNameMiddleware : IMiddleware<EtlContext>
{
    private readonly IProductLookup _productLookup; // интерфейс-стратегия внутри middleware

    public EnrichProductNameMiddleware(IProductLookup productLookup)
    {
        _productLookup = productLookup;
    }

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = EnrichStream(context.DataStream);
        return await next(context);
    }

    private async IAsyncEnumerable<object> EnrichStream(IAsyncEnumerable<object> source)
    {
        await foreach (var item in source)
        {
            if (item is IDictionary<string, object> dict && dict.TryGetValue("ProductCode", out var codeObj))
            {
                var productName = await _productLookup.GetProductNameAsync(codeObj?.ToString());
                dict["ProductName"] = productName ?? "Unknown";
            }
            yield return item;
        }
    }
}

public interface IProductLookup
{
    Task<string?> GetProductNameAsync(string? productCode);
}

public class DummyProductLookup : IProductLookup
{
    private readonly Dictionary<string, string> _products = new()
    {
        ["PRD-100"] = "Wireless Mouse",
        ["PRD-201"] = "Mechanical Keyboard",
        ["PRD-102"] = "USB Cable",
        ["PRD-303"] = "Mouse Pad",
        ["PRD-405"] = "4K Monitor",
        ["PRD-107"] = "Webcam",
        ["PRD-210"] = "Laptop Stand",
        ["PRD-103"] = "Desk Mat",
        ["PRD-310"] = "USB Hub",
    };

    public Task<string?> GetProductNameAsync(string? productCode)
    {
        _products.TryGetValue(productCode ?? "", out var name);
        return Task.FromResult(name);
    }
}
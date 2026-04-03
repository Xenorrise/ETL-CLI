using ETL_CLI.Core;
using ETL_CLI.Interfaces;

namespace ETL_CLI.Middlewares;

public class ValidateMiddleware : IMiddleware<EtlContext>
{
    private readonly HashSet<string> _requiredFields = new() { "TransactionId", "Amount", "Currency", "Status" };

    public async Task<EtlContext> ProcessAsync(EtlContext context, Func<EtlContext, Task<EtlContext>> next)
    {
        context.DataStream = ValidateStream(context.DataStream);
        return await next(context);
    }

    private async IAsyncEnumerable<object> ValidateStream(IAsyncEnumerable<object> source)
    {
        await foreach (var item in source)
        {
            if (item is not IDictionary<string, object> dict)
            {
                continue;
            }

            bool valid = true;
            foreach (var field in _requiredFields)
            {
                if (!dict.ContainsKey(field) || dict[field] == null || string.IsNullOrWhiteSpace(dict[field]?.ToString()))
                {
                    valid = false;
                    break;
                }
            }

            if (valid && dict.TryGetValue("Amount", out var amountObj))
            {
                if (!decimal.TryParse(amountObj?.ToString(), out var amount) || amount < 0)
                    valid = false;
            }

            if (valid)
                yield return dict;
        }
    }
}
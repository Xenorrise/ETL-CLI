using ETL_CLI.Interfaces;

namespace ETL_CLI.Core;

// Chain of Responsibility Pattern
public class Pipeline<TContext> where TContext : class
{
	private readonly List<IMiddleware<TContext>> _middlewares = new();

	public Pipeline<TContext> Use(IMiddleware<TContext> middleware)
	{
		_middlewares.Add(middleware);
		return this;
	}

	    public async Task<TContext> ExecuteAsync(TContext initialContext)
    {
        if (_middlewares.Count == 0)
            return initialContext;

        Func<TContext, Task<TContext>> final = ctx => Task.FromResult(ctx);

		Func<TContext, Task<TContext>> pipeline = ctx => _middlewares.Last().ProcessAsync(ctx, final);
		
        for (int i = _middlewares.Count - 2; i >= 0; i--)
        {
            var current = _middlewares[i];
            var next = pipeline;
            pipeline = ctx => current.ProcessAsync(ctx, next);
        }

        return await pipeline(initialContext);
    }
}
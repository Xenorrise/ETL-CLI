namespace ETL_CLI.Interfaces;

public interface IMiddleware<TContext>
{
    Task<TContext> ProcessAsync(TContext context, Func<TContext, Task<TContext>> next);
}
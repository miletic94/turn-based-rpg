public interface IConsideration<TContext, TReturnEvaluate>
{
    TReturnEvaluate Evaluate(TContext context);
}
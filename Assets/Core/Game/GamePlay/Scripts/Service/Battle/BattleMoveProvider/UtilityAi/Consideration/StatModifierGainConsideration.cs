using System;

public class StatModifierGainConsideration : IConsideration<BattleContext, float>
{
    public float Evaluate(BattleContext context)
    {
        return Math.Min((n * p - 1) / n, 1);
    }
}
using System;

public class StatModifierTimeConsideration : IConsideration<BattleContext, float>
{
    private float _statModifierPreference;
    public float Evaluate(BattleContext context)
    {
        var turnNumber = context.TurnNumber;
        return (float)(1 / Math.Pow(1 + 0.2f * Math.E, 0.5 * turnNumber / _statModifierPreference + 5));
    }
}
using System;

public class HealthDesireConsideration : IConsideration<BattleContext, float>
{
    private float _healthPreference;
    public float Evaluate(BattleContext context)
    {
        var currentHp = context.CurrentActor.Health;
        var maxHp = context.CurrentActor.BaseHealth;

        return (float)(1 / Math.Pow(1 + 0.68f * Math.E, -currentHp * (6 / _healthPreference) / maxHp + 6));
    }
}
using System;

public class ThreatConsideration : IConsideration<BattleContext, float>
{
    private float threatAversion;
    private float _maxDmg = 30f;
    public float Evaluate(BattleContext context)
    {
        var actorHp = context.CurrentActor.Health;
        return Math.Min(_maxDmg / actorHp * threatAversion, 1);
    }
}
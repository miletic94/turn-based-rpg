using System;
public class AttackDesireConsideration : IConsideration<BattleContext, float>
{
    // These are parameters that could be changed or made dependant on other parameters like actual max damage (which now isn't very practical)
    private float _maxDmg = 30f;
    private float _minDmg = 5f;
    private float _attackPreference;
    public float Evaluate(BattleContext context)
    {
        var enemyHp = context.CurrentTarget.Health;
        return Math.Max(Math.Min((1 - (enemyHp - _minDmg) / (_maxDmg - _minDmg)) * (1 - _attackPreference) + _attackPreference, 1), _attackPreference);
    }
}
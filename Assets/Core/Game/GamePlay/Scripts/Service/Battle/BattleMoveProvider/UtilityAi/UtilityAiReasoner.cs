using System.Collections.Generic;
using UnityEngine;

public enum ConsiderationType
{
    None,
    AttackDesire,
    HealthDesire,
    StatModifierTime,
    Threat
}

public class UtilityReasoner : IMoveProvider
{
    Dictionary<ConsiderationType, IConsideration<BattleContext, float>> _considerations = new()
    {
        {ConsiderationType.AttackDesire, new AttackDesireConsideration()},
        {ConsiderationType.HealthDesire, new HealthDesireConsideration()},
        {ConsiderationType.StatModifierTime, new StatModifierTimeConsideration()},
        {ConsiderationType.Threat, new ThreatConsideration()},
    };
    public async Awaitable<Move> GetMove(
           BattleContext context)
    {
        var moves = context.CurrentActor.Moves;
        foreach (var move in moves)
        {
            List<float> moveUtilityList = new();
            foreach (var healthModifier in move.HealthModifiers)
            {
                float healthModifierUtility;
                switch (healthModifier.Type)
                {
                    case HealthModifierType.Damage:
                        {
                            var attack = _considerations[ConsiderationType.AttackDesire].Evaluate(context);
                            var threat = _considerations[ConsiderationType.Threat].Evaluate(context);
                            healthModifierUtility = (attack + (1 - threat)) / 2;
                            break;
                        }
                    case HealthModifierType.Heal:
                        {
                            var health = _considerations[ConsiderationType.HealthDesire].Evaluate(context);
                            var threat = _considerations[ConsiderationType.Threat].Evaluate(context);
                            healthModifierUtility = (health + threat) / 2;
                            break;
                        }
                    default:
                        {
                            healthModifierUtility = 0;
                            break;
                        }
                }
                moveUtilityList.Add(healthModifierUtility);
            }

            foreach (var statModifier in move.StatModifiers)
            {
                var gain =
            }
        }
    }
}


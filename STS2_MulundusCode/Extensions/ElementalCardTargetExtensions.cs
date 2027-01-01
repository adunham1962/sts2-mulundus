using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace STS2_Mulundus.STS2_MulundusCode.Extensions;

public static class ElementalCardTargetExtensions
{
    public static bool TargetsCreature(this CardPlay cardPlay, Creature creature, bool randomHit = false)
    {
        var caster = cardPlay.Card.Owner.Creature;
        return cardPlay.Card.TargetType switch
        {
            TargetType.Self or TargetType.None => creature == caster,
            TargetType.AllEnemies => creature.Side != caster.Side,
            TargetType.AllAllies => creature.Side == caster.Side,
            TargetType.RandomEnemy => cardPlay.Target == creature || randomHit,
            TargetType.AnyEnemy or TargetType.AnyPlayer or TargetType.AnyAlly => cardPlay.Target == creature,
            _ => cardPlay.Target == creature
        };
    }
}

using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace STS2_Mulundus.STS2_MulundusCode.Cards;

public abstract class MulundusCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    ConstructedCardModel(cost, type, rarity, target)
{

    protected async Task Absorb<TPower>(PlayerChoiceContext context, IReadOnlyList<Creature> targets) where TPower : PowerModel
    {
        var amount = targets.Sum(creature => creature.GetPowerAmount<TPower>());
        foreach (var creature in targets)
        {
            await PowerCmd.Remove<TPower>(creature);
        }
        await CommonActions.ApplySelf<TPower>(context, this, amount);
    }
    
    protected async Task Absorb<TPower>(PlayerChoiceContext context, Creature target) where TPower : PowerModel
    {
        var amount = target.GetPowerAmount<TPower>();

        await PowerCmd.Remove<TPower>(target);
        await CommonActions.ApplySelf<TPower>(context, this, amount);
    }

    protected async Task<int> Consume<TPower>(IReadOnlyList<Creature> targets) where TPower : PowerModel
    {
        var amount = targets.Sum(creature => creature.GetPowerAmount<TPower>());
        foreach (var creature in targets)
        {
            await PowerCmd.Remove<TPower>(creature);
        }

        return amount;
    }
    
    public static async Task<int> Consume<TPower>(Creature target) where TPower : PowerModel
    {
        var amount = target.GetPowerAmount<TPower>();
        await PowerCmd.Remove<TPower>(target);
        return amount;
    }

    protected async Task PlayAgainstRandom(CardModel card, PlayerChoiceContext choiceContext)
    {
        var target = card.TargetType switch
        {
            TargetType.AnyEnemy => GetRandomTarget(card),
            TargetType.Self => Owner.Creature,
            _ => null
        };
        await CardCmd.AutoPlay(choiceContext, card, target);
    }
    
    protected Creature GetRandomTarget(CardModel card)
    {
        var target = Owner.Creature;
        if (card.TargetType != TargetType.AnyEnemy || CombatState == null) return target;
        var random = Owner.RunState.Rng.CombatTargets.NextInt(CombatState.HittableEnemies.Count);

        target = CombatState.HittableEnemies[random];

        return target;
    }
    
    protected bool HasIntent(Creature creature, IntentType intentType)
    {
        return creature.Monster?.NextMove.Intents.Any(intent => intent.IntentType == intentType) ?? false;
    }
    
}
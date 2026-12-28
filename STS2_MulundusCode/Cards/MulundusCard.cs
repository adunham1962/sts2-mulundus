using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

namespace STS2_Mulundus.STS2_MulundusCode.Cards;

public abstract class MulundusCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    ConstructedCardModel(cost, type, rarity, target)
{
    protected IEnumerable<CardModel> LatestCardsCreated = [];
    protected bool ShouldGlowGoldFromBalance => HasBalanceEffect &&
                                                (PileType.Hand.GetPile(Owner).Cards
                                                    .Count(c => c.Type == CardType.Attack) == PileType.Hand
                                                    .GetPile(Owner).Cards.Count(c => c.Type == CardType.Skill) || PileType.Hand.GetPile(Owner).Cards.Any(c => c is Balance));

    protected virtual bool HasBalanceEffect => false;

    protected bool TreatAsBalancedWhilePlaying
    {
        get
        {
            if (!HasBalanceEffect)
                return false;

            var hand = PileType.Hand.GetPile(Owner).Cards;
            if (hand.Any(c => c is Balance))
                return true;

            var attacks = hand.Count(c => c.Type == CardType.Attack);
            var skills = hand.Count(c => c.Type == CardType.Skill);

            if (!hand.Contains(this))
            {
                if (Type == CardType.Attack)
                {
                    attacks++;
                }

                if (Type == CardType.Skill)
                {
                    skills++;
                }
            }

            return attacks == skills;
        }
    }
    public override Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (this.IsStance())
        {
            GiveSingleTurnRetain();
        }

        return Task.CompletedTask;
    }

    public override Task AfterFlush(PlayerChoiceContext choiceContext, Player player, IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        if (retainedCards.Any(card => card.IsStance() && card == this))
        {
            EnergyCost.SetUntilPlayed(EnergyCost.GetResolved() - 1);
        }
        
        return Task.CompletedTask;
    }
    
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card == this && card.IsGrim())
        {
            await PlayAgainstRandom(card, choiceContext);
            await CardPileCmd.Add(card, PileType.Exhaust);
        }
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner != Owner) return Task.CompletedTask;
        
        if (card.IsStance() && card == this)
        {
            CardPileCmd.RemoveFromCombat(card);
        }

        if (card.HasSink() && card == this)
        {
            var cards = PileType.Hand.GetPile(Owner).Cards.ToList().Where(c => c.IsStance());
            foreach (var cardModel in cards)
            {
                if (!LatestCardsCreated.Contains(cardModel))
                    CardPileCmd.RemoveFromCombat(cardModel);
            }
        }

        return Task.CompletedTask;
    }
    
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

    protected async Task<int> Consume<TPower>(Creature target) where TPower : PowerModel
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

    private Creature GetRandomTarget(CardModel card)
    {
        var target = Owner.Creature;
        if (card.TargetType != TargetType.AnyEnemy || CombatState == null) return target;
        var random = Owner.RunState.Rng.CombatTargets.NextInt(CombatState.HittableEnemies.Count);

        target = CombatState.HittableEnemies[random];

        return target;
    }
    
    protected static bool HasIntent(Creature creature, IntentType intentType)
    {
        return creature.Monster?.NextMove.Intents.Any(intent => intent.IntentType == intentType) ?? false;
    }
    
}
using STS2_Mulundus.STS2_MulundusCode.Powers;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace STS2_Mulundus.STS2_MulundusCode.Cards;

public abstract class MulundusCard : ConstructedCardModel
{
    protected MulundusCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        // Elemental subtypes and related keywords aren't PowerVars.
        WithTips(GetMechanicHoverTips);
    }

    private static IEnumerable<IHoverTip> GetMechanicHoverTips(CardModel card)
    {
        if ((card.IsWater() && (card.Type == CardType.Attack || card.GainsBlock)) || card.IsFire() || card.IsWood())
            yield return HoverTipFactory.FromPower<DrenchedPower>();
        if (card.IsWater() || card.IsWood() ||
            card.Keywords.Contains(HeartwoodRangerKeywords.Sow) ||
            card.Keywords.Contains(HeartwoodRangerKeywords.Cultivate))
            yield return HoverTipFactory.FromPower<SownPower>();
        if (card.Keywords.Contains(EmeraldMonkKeywords.Sink))
            yield return HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Stance);
    }

    protected IEnumerable<CardModel> LatestCardsCreated = [];
    protected bool ShouldGlowGoldFromBalance => HasBalanceEffect && Owner.IsBalanced();

    protected virtual bool HasBalanceEffect => false;

    protected bool TreatAsBalancedWhilePlaying => HasBalanceEffect && Owner.IsBalanced(this);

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

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner != Owner) return;
        
        if (card.IsStance() && card == this)
        {
            await CardPileCmd.RemoveFromCombat(card);
        }

        if (card.HasSink() && card == this)
        {
            var cards = PileType.Hand.GetPile(Owner).Cards.ToList().Where(c => c.IsStance());
            foreach (var cardModel in cards)
            {
                if (!LatestCardsCreated.Contains(cardModel))
                    await CardPileCmd.RemoveFromCombat(cardModel);
            }
        }
    }
    
    protected async Task Sow(PlayerChoiceContext context, int amount)
    {
        if (amount > 0)
            await PowerCmd.Apply<SownPower>(context, Owner.Creature, amount, Owner.Creature, this);
    }

    protected async Task<int> ConsumeSown()
    {
        var amount = Owner.Creature.GetPowerAmount<SownPower>();
        return amount > 0 ? await Consume<SownPower>(Owner.Creature) : 0;
    }

    protected Task Cultivate<TPower>(PlayerChoiceContext context, Creature? target) where TPower : PowerModel =>
        target is null ? Task.CompletedTask : Cultivate<TPower>(context, new[] { target });

    protected async Task Cultivate<TPower>(PlayerChoiceContext context, IEnumerable<Creature> targets) where TPower : PowerModel
    {
        var livingTargets = targets.Where(target => target.IsAlive).Distinct().ToList();
        if (livingTargets.Count == 0)
            return;

        var amount = await ConsumeSown();
        if (amount <= 0)
            return;

        await PowerCmd.Apply<TPower>(context, livingTargets, amount, Owner.Creature, this);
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
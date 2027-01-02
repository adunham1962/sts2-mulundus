using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class PearlOfThePrimordialSea : STS2_MulundusRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<DrenchedPower>(), HoverTipFactory.FromPower<SownPower>()];

    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/pearl_of_the_primordial_sea.png";

    private bool _usedThisTurn;

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (_usedThisTurn || card.Owner != Owner || !card.IsWater() || card.EnergyCost.CostsX || originalCost <= 0)
            return false;

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;

        if (_usedThisTurn || card.Owner != Owner || !card.IsWater())
            return Task.CompletedTask;

        _usedThisTurn = true;

        Flash();
        RefreshWaterCardCosts();

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;

        _usedThisTurn = false;
        RefreshWaterCardCosts();

        return Task.CompletedTask;
    }

    private void RefreshWaterCardCosts()
    {
        if (Owner.PlayerCombatState is null)
            return;

        var list = PileType.Hand.GetPile(Owner).Cards.ToList();
        foreach (var card in list.Where(card => card.IsWater()))
        {
            card.InvokeEnergyCostChanged();
        }
    }
}
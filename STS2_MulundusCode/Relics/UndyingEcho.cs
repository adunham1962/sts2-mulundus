using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class UndyingEcho : STS2_MulundusRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/undying_echo.png";
    private bool _usedThisCombat;

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner != Owner || _usedThisCombat || !Owner.Creature.IsAlive ||
            card.Type is CardType.Status or CardType.Curse ||
            Owner.Creature.CombatState is not { } combatState)
            return;

        _usedThisCombat = true;
        Flash();
        var clone = card.Pile is not null && card.Pile.Type.IsCombatPile()
            ? card.CreateClone()
            : combatState.CloneCard(card);
        await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Discard, Owner);
    }

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }
}

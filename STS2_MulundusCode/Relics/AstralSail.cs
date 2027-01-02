using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class AstralSail : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/astral_sail.png";
    private CardModel? _retainedCard;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain), HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive)
            return;

        _retainedCard = null;
        if (!PileType.Hand.GetPile(Owner).Cards.Any(CanRetain))
            return;

        var prefs = new CardSelectorPrefs(
            new LocString("relics", "STS2_MULUNDUS-ASTRAL_SAIL.selectionScreenPrompt"), 0, 1)
        {
            RequireManualConfirmation = true
        };
        var card = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, CanRetain, this)).FirstOrDefault();

        if (card is null)
            return;

        Flash();
        card.GiveSingleTurnRetain();
        _retainedCard = card;
    }

    private static bool CanRetain(CardModel card) =>
        !card.Keywords.Contains(CardKeyword.Ethereal);

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return Task.CompletedTask;

        var card = _retainedCard;
        _retainedCard = null;
        if (card is not null && card.Pile?.Type == PileType.Hand && !card.EnergyCost.CostsX)
            card.EnergyCost.SetThisTurn(Math.Max(0, card.EnergyCost.GetResolved() - 1), true);

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _retainedCard = null;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _retainedCard = null;
        return Task.CompletedTask;
    }
}

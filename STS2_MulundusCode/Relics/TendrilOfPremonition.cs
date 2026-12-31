using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class TendrilOfPremonition : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/tendril_of_premonition.png";

    private bool _usedThisCombat;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || _usedThisCombat || !Owner.Creature.IsAlive)
            return;

        _usedThisCombat = true;
        var drawPile = PileType.Draw.GetPile(Owner);
        var cards = drawPile.Cards.ToList();
        var count = Math.Min(2, cards.Count);

        if (count == 0)
            return;

        Flash();
        var prefs = new CardSelectorPrefs(new LocString("relics", "STS2_MULUNDUS-TENDRIL_OF_PREMONITION.selectionScreenPrompt"), count);
        var selected = (await CardSelectCmd.FromSimpleGrid(choiceContext, cards, Owner, prefs)).ToList();

        foreach (var card in selected.AsEnumerable().Reverse())
            drawPile.MoveToTopInternal(card);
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

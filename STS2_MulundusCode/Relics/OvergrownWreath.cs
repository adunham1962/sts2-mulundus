using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class OvergrownWreath : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/overgrown_wreath.png";
    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner.Creature, 5,
            ValueProp.Unpowered | ValueProp.Unblockable, Owner.Creature);
        if (!Owner.Creature.IsAlive || PileType.Deck.GetPile(Owner).Cards.Count == 0) return;

        var prefs = new CardSelectorPrefs(new LocString("relics", "STS2_MULUNDUS-OVERGROWN_WREATH.selectionScreenPrompt"), 1);
        var selected = (await CardSelectCmd.FromDeckGeneric(Owner, prefs)).FirstOrDefault();
        if (selected is null) return;
        var copy = Owner.RunState.CloneCard(selected);
        var result = await CardPileCmd.Add(copy, PileType.Deck);
        CardCmd.PreviewCardPileAdd([result], 2f);
    }
}

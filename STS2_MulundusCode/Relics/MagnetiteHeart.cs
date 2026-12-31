using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class MagnetiteHeart : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/magnetite_heart.png";

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || !Owner.Creature.IsAlive)
            return;

        var attacks = PileType.Discard.GetPile(Owner).Cards.Where(card => card.Type == CardType.Attack).ToList();

        if (attacks.Count == 0)
            return;

        var card = attacks[Owner.RunState.Rng.CombatCardSelection.NextInt(attacks.Count)];

        Flash();
        await CardPileCmd.Add(card, PileType.Hand);
    }
}

using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class StillwaterMirror : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/stillwater_mirror.png";

    private bool _usedThisCombat;

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (_usedThisCombat ||
            card.Owner != Owner ||
            card.Type != CardType.Skill ||
            card.EnergyCost.CostsX ||
            card.EnergyCost.GetResolved() < 2)
            return playCount;

        return playCount + 1;
    }

    public override Task AfterModifyingCardPlayCount(CardModel card)
    {
        _usedThisCombat = true;

        Flash();

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;

        return Task.CompletedTask;
    }
}
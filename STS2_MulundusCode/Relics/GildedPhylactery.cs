using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class GildedPhylactery : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/gilded_phylactery.png";
    private bool _usedThisCombat;

    public override bool ShouldDie(Creature creature) =>
        creature != Owner.Creature || creature.CombatState is null || _usedThisCombat || Owner.Gold < 100;

    public override async Task AfterPreventingDeath(Creature creature)
    {
        if (creature != Owner.Creature || _usedThisCombat)
            return;

        _usedThisCombat = true;
        Flash();
        await PlayerCmd.LoseGold(100, Owner, GoldLossType.Lost);
        await CreatureCmd.SetCurrentHp(creature, 1);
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

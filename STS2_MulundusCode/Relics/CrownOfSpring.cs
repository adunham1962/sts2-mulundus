using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class CrownOfSpring : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/crown_of_spring.png";
    private bool _usedThisCombat;

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (_usedThisCombat || creature != Owner.Creature || !creature.IsAlive ||
            creature.CombatState is null || delta >= 0 ||
            creature.CurrentHp * 2 >= creature.MaxHp || (creature.CurrentHp - delta) * 2 < creature.MaxHp)
            return;
        _usedThisCombat = true;
        Flash();
        await CreatureCmd.Heal(creature, 8);
        await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), 2, Owner);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }
}

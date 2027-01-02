using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class GildedBlessing : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/gilded_blessing.png";
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>(),
        HoverTipFactory.FromPower<ConstitutionPower>(),
        HoverTipFactory.FromPower<IntelligencePower>(),
        HoverTipFactory.FromPower<WisdomPower>()
    ];

    public override async Task AfterObtained()
    {
        var creature = Owner.Creature;
        var remaining = Math.Max(1, creature.MaxHp / 2);
        var loss = creature.MaxHp - remaining;
        if (loss > 0)
            await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), creature, loss, false);
    }

    public override async Task BeforeCombatStart()
    {
        var creature = Owner.Creature;
        var context = new ThrowingPlayerChoiceContext();
        Flash();
        await PowerCmd.Apply<StrengthPower>(context, creature, 3m, creature, null);
        await PowerCmd.Apply<DexterityPower>(context, creature, 3m, creature, null);
        await PowerCmd.Apply<ConstitutionPower>(context, creature, 3m, creature, null);
        await PowerCmd.Apply<IntelligencePower>(context, creature, 3m, creature, null);
        await PowerCmd.Apply<WisdomPower>(context, creature, 3m, creature, null);
    }
}

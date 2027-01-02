using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class SapwoodStaff : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/sapwood_staff.png";
    public override bool HasUponPickupEffect => true;
    public override bool IsAllowedAtNeow(Player player) => player.Character is HeartwoodRanger;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, ..HoverTipFactory.FromRelic<HeartwoodStaff>(), HoverTipFactory.FromPower<WisdomPower>(),
            HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Sow)];

    public override async Task AfterObtained()
    {
        if (Owner.Relics.OfType<HeartwoodStaff>().FirstOrDefault() is { } staff)
            await RelicCmd.Remove(staff);
    }

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<WisdomPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, null);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive) return;
        Flash();
        await PowerCmd.Apply<SownPower>(choiceContext, Owner.Creature, 5, Owner.Creature, null);
    }
}

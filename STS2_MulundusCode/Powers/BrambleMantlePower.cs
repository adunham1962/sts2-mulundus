using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BrambleMantlePower() : STS2_MulundusPower()
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<ThornsPower>()];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    // ARTIST: Aranagraphics (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/bramble_mantle_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/bramble_mantle_power.png";

    private int _applications;
    public void RegisterApplication() => _applications++;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || !participants.Contains(Owner) || !Owner.IsAlive ||
            Owner.Player?.PlayerCombatState is not { } state || state.Energy <= 0)
            return;
        var energy = state.Energy;
        Flash();
        await PowerCmd.Apply<ThornsPower>(choiceContext, Owner, energy * Math.Max(1, _applications), Owner, null);
        await CreatureCmd.GainBlock(Owner, new BlockVar(Amount * energy, ValueProp.Unpowered), null);
    }
}

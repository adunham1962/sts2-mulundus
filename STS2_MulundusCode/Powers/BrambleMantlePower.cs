using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BrambleMantlePower() : STS2_MulundusPower()
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    // ARTIST: Aranagraphics (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/bramble_mantle_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/bramble_mantle_power.png";

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature == Owner && amount > 0)
        {
            await CommonActions.Apply<ThornsPower>(new ThrowingPlayerChoiceContext(), Owner, cardSource, Amount);
        }
    }
}
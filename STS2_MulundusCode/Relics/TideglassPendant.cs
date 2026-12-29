using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class TideglassPendant() : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/tideglass_pendant.png";
    
    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner || player.PlayerCombatState == null)
            return count;

        return player.PlayerCombatState.TurnNumber % 2 == 1
            ? count + 2
            : count - 1;
    }
}
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class OverturnedLeaf : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/overturned_leaf.png";
    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        var options = CardCreationOptions.ForNonCombatWithUniformOdds([Owner.Character.CardPool],
            c => c.Rarity == CardRarity.Uncommon);
        var reward = new CardReward(options, 3, Owner);
        reward.Populate();
        await reward.SelectUnsynchronized();
    }
}

using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class BenefactorsLedger : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/benefactors_ledger.png";
    private int _goldSpent;

    [SavedProperty]
    public int GoldSpent
    {
        get => _goldSpent;
        set
        {
            AssertMutable();
            _goldSpent = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override bool ShowCounter => true;
    public override int DisplayAmount => GoldSpent;

    public async Task RecordSpending(int amount)
    {
        if (amount <= 0)
            return;

        var total = GoldSpent + amount;
        GoldSpent = total % 100;
        var maxHp = total / 100 * 3;
        if (maxHp <= 0)
            return;

        Flash();
        await CreatureCmd.GainMaxHp(Owner.Creature, maxHp);
    }
}

using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class AstralSextant : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/astral_sextant.png";
    private int _discovery;
    private int _lastDiscoveryFloor = -1;
    private bool _usedThisCombat;

    [SavedProperty]
    public int Discovery
    {
        get => _discovery;
        set
        {
            AssertMutable();
            _discovery = value;
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public int LastDiscoveryFloor
    {
        get => _lastDiscoveryFloor;
        set
        {
            AssertMutable();
            _lastDiscoveryFloor = value;
        }
    }

    public override bool ShowCounter => true;
    public override int DisplayAmount => Discovery;

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        var run = Owner.RunState;
        if (run.CurrentMapPoint?.PointType == MapPointType.Unknown && LastDiscoveryFloor != run.TotalFloor)
        {
            LastDiscoveryFloor = run.TotalFloor;
            Discovery++;
            Flash();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || _usedThisCombat || !Owner.Creature.IsAlive)
            return;

        _usedThisCombat = true;
        var amount = Discovery;
        if (amount <= 0)
            return;

        Discovery = 0;
        Flash();
        await PlayerCmd.GainEnergy(amount, Owner);
        await CardPileCmd.Draw(choiceContext, amount, Owner);
    }

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }
}

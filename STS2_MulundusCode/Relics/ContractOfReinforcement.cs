using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class ContractOfReinforcement : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/contract_of_reinforcement.png";
    private bool _checkedThisCombat;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || _checkedThisCombat || !Owner.Creature.IsAlive)
            return;

        _checkedThisCombat = true;
        if (Owner.RunState.CurrentRoom?.RoomType is not (RoomType.Elite or RoomType.Boss) || Owner.Gold < 30)
            return;

        Flash();
        await PlayerCmd.LoseGold(30, Owner, GoldLossType.Spent);
        await PlayerCmd.GainEnergy(2, Owner);
        await CardPileCmd.Draw(choiceContext, 2, Owner);
    }

    public override Task BeforeCombatStart()
    {
        _checkedThisCombat = false;
        return Task.CompletedTask;
    }
}

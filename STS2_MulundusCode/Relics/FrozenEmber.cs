using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class FrozenEmber : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/frozen_ember.png";

    private const int MaxFrost = 2;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromOrb<FrostOrb>(),
        HoverTipFactory.Static(StaticHoverTip.Channeling)
    ];

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Creature.Side || !Owner.Creature.IsAlive || !participants.Contains(Owner.Creature))
            return;

        var playerState = Owner.PlayerCombatState;

        if (playerState is null)
            return;

        var frostAmount = Math.Clamp(playerState.Energy, 0, MaxFrost);

        if (frostAmount == 0)
            return;

        Flash();

        for (var i = 0; i < frostAmount; i++)
        {
            await OrbCmd.Channel<FrostOrb>(
                choiceContext, Owner);
        }
    }
}
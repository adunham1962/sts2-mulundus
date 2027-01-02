using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class CosmicScales : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/cosmic_scales.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Balanced), HoverTipFactory.FromPower<StrengthPower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive || Owner.Creature.CombatState is not { } combatState)
            return;

        Flash();
        if (Owner.IsBalanced())
        {
            var missing = Math.Max(0, 10 - PileType.Hand.GetPile(Owner).Cards.Count);
            if (missing > 0)
                await CardPileCmd.Draw(choiceContext, missing, Owner);

            return;
        }

        var enemies = combatState.HittableEnemies.ToList();
        var target = enemies.Count > 0
            ? enemies[Owner.RunState.Rng.CombatTargets.NextInt(enemies.Count)]
            : null;

        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
        if (target is { IsAlive: true })
            await PowerCmd.Apply<StrengthPower>(choiceContext, target, 1m, Owner.Creature, null);
    }
}

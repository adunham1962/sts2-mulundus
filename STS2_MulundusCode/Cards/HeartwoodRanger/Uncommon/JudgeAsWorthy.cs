using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class JudgeAsWorthy : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/judge_as_worthy.png";
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override bool HasEnergyCostX => true;

    public JudgeAsWorthy() : base(-1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
    {
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var count = ResolveEnergyXValue();
        if (IsUpgraded) ++count;
        if (count <= 0 || play.Target is not { IsAlive: true } target || target == Owner.Creature)
            return;

        await CreatureCmd.Damage(choiceContext, Owner.Creature,
            new DamageVar(count, ValueProp.Unpowered | ValueProp.Unblockable), Owner.Creature);
        await CreatureCmd.Heal(target, count * 2);
    }
}
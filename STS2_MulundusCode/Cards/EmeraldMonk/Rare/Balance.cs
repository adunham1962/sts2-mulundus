using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class Balance : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/balance.png";
    public Balance() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust);
        WithPower<BalancePower>(1);
        WithTip(EmeraldMonkKeywords.Balanced);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var wasBalanced = Owner.IsBalanced();
        await CommonActions.ApplySelf<BalancePower>(choiceContext, this);

        if (!wasBalanced && Owner.IsBalanced() &&
            Owner.Creature.GetPower<PerfectlyBalancedPower>() is { } perfectlyBalanced)
            await perfectlyBalanced.OnForcedBalanceActivated(Owner);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
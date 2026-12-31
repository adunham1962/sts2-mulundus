using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class UnbreakableWill : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/unbreakable_will.png";
    public UnbreakableWill() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithPower<ConstitutionPower>(6);
    }

    protected override async Task OnPlay(
            PlayerChoiceContext choiceContext,
            CardPlay play)
    {
        await CommonActions.ApplySelf<ConstitutionPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}